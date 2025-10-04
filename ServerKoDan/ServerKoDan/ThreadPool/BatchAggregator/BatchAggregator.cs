using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ServerKoDan.Models;
using System.Collections.Concurrent;
using System.Data;

namespace ServerKoDan.ThreadPool.BatchAggregator
{
    public class BatchAggregator
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ConcurrentQueue<object> _queue = new();
        private readonly int _maxBatchSize;
        private readonly int _flushIntervalMs;

        public BatchAggregator(IServiceScopeFactory scopeFactory, int maxBatchSize = 10000, int flushIntervalMs = 2000, int workerCount = 2)
        {
            _scopeFactory = scopeFactory;
            _maxBatchSize = maxBatchSize;
            _flushIntervalMs = flushIntervalMs;

            for (int i = 0; i < workerCount; i++)
            {
                var thread = new Thread(Run) { IsBackground = true };
                thread.Start();
            }
        }

        public void Enqueue(object obj)
        {
            _queue.Enqueue(obj);
        }

        private void Run()
        {
            var batch = new List<object>();

            while (true)
            {
                Thread.Sleep(_flushIntervalMs);

                batch.Clear();
                while (_queue.TryDequeue(out var obj))
                {
                    batch.Add(obj);
                    if (batch.Count >= _maxBatchSize)
                        break;
                }

                if (batch.Count > 0)
                {
                    FlushBatch(batch);
                }
            }
        }

        private void FlushBatch(List<object> batch)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<dbkodanContext>();
            var conn = db.Database.GetDbConnection() as SqlConnection;
            if (conn.State != System.Data.ConnectionState.Open) conn.Open();

            var autos = batch.OfType<MyAuto>().ToList();
            if (autos.Any())
            {
                var table = new DataTable();
                table.Columns.Add("Stamp", typeof(string));
                table.Columns.Add("Model", typeof(string));
                table.Columns.Add("Yearofman", typeof(int));
                table.Columns.Add("Cityofman", typeof(string));
                table.Columns.Add("Engine", typeof(string));

                foreach (var auto in autos)
                    table.Rows.Add(auto.Stamp, auto.Model, auto.Yearofman ?? 0, auto.Cityofman, auto.Engine);

                using var bulk = new SqlBulkCopy(conn)
                {
                    DestinationTableName = "MyAuto"
                };

                bulk.ColumnMappings.Add("Stamp", "stamp");
                bulk.ColumnMappings.Add("Model", "model");
                bulk.ColumnMappings.Add("Yearofman", "yearofman");
                bulk.ColumnMappings.Add("Cityofman", "cityofman");
                bulk.ColumnMappings.Add("Engine", "engine");

                bulk.WriteToServer(table);

            }

            var products = batch.OfType<MyProduct>().ToList();
            if (products.Any())
            {
                var table = new DataTable();
                table.Columns.Add("Name", typeof(string));
                table.Columns.Add("Description", typeof(string));
                table.Columns.Add("Price", typeof(decimal));
                table.Columns.Add("Quantity", typeof(int));
                table.Columns.Add("CreatedAt", typeof(DateTime));

                foreach (var p in products)
                    table.Rows.Add(p.Name, p.Description, p.Price, p.Quantity, p.CreatedAt);

                using var bulk = new SqlBulkCopy(conn)
                {
                    DestinationTableName = "MyProducts"
                };

                bulk.ColumnMappings.Add("Name", "Name");
                bulk.ColumnMappings.Add("Description", "Description");
                bulk.ColumnMappings.Add("Price", "Price");
                bulk.ColumnMappings.Add("Quantity", "Quantity");
                bulk.ColumnMappings.Add("CreatedAt", "CreatedAt");

                bulk.WriteToServer(table);
            }

            var users = batch.OfType<MyUser>().ToList();
            if (users.Any())
            {
                var table = new DataTable();
                table.Columns.Add("Name", typeof(string));
                table.Columns.Add("Surname", typeof(string));
                table.Columns.Add("Yearold", typeof(int));
                table.Columns.Add("City", typeof(string));

                foreach (var u in users)
                    table.Rows.Add(u.Name, u.Surname, u.Yearold ?? 0, u.City);

                using var bulk = new SqlBulkCopy(conn)
                {
                    DestinationTableName = "MyUser"
                };

                bulk.ColumnMappings.Add("Name", "name");
                bulk.ColumnMappings.Add("Surname", "surname");
                bulk.ColumnMappings.Add("Yearold", "yearold");
                bulk.ColumnMappings.Add("City", "city");
                bulk.WriteToServer(table);
            }
        }

    }

}
