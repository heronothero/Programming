using Newtonsoft.Json;
using ObjectOrientedPractics.Model;
using ObjectOrientedPractics.Model.Orders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace ObjectOrientedPractics.Services
{
    internal static class ProjectSerializer
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            TypeNameHandling = TypeNameHandling.Auto,
            MetadataPropertyHandling = MetadataPropertyHandling.ReadAhead,
            ObjectCreationHandling = ObjectCreationHandling.Replace
        };

        /// <summary>
        /// Обрабатывает функцию сохранения данных
        /// </summary>
        /// <param name="path">Путь к файлу</param>
        /// <param name="items">Данные</param>
        public static void Save(string path, Store store)
        {
            if (store == null) throw new ArgumentNullException(nameof(store));
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            string json = JsonConvert.SerializeObject(store, Settings);
            string temporaryPath = path + ".tmp";
            File.WriteAllText(temporaryPath, json);
            if (File.Exists(path)) File.Replace(temporaryPath, path, null);
            else File.Move(temporaryPath, path);
        }

        /// <summary>
        /// Выгрузка данных из файла
        /// </summary>
        /// <param name="path">Путь к файул</param>
        /// <returns>Возвращает данные, сохраненные в файле</returns>
        public static Store Load(string path)
        {
            if (!File.Exists(path)) return new Store();
            string json = File.ReadAllText(path);
            Store store = JsonConvert.DeserializeObject<Store>(json, Settings) ?? new Store();
            if (store.Items == null) store.Items = new System.Collections.Generic.List<Item>();
            if (store.Customers == null) store.Customers = new System.Collections.Generic.List<Customer>();
            if (store.ArchivedCustomers == null) store.ArchivedCustomers = new System.Collections.Generic.List<Customer>();

            foreach (Customer customer in store.Customers.Concat(store.ArchivedCustomers))
            {
                if (customer == null) continue;
                if (customer.Cart == null) customer.Cart = new Cart();
                if (customer.Orders == null) customer.Orders = new System.Collections.Generic.List<Order>();
                if (customer.Discounts == null) customer.Discounts = new System.Collections.Generic.List<IDiscount>();
                if (customer.Address == null) customer.Address = new Address();
            }

            int maxItemId = store.Items.Count == 0 ? 0 : store.Items.Max(x => x.Id);
            int maxCustomerId = store.Customers.Concat(store.ArchivedCustomers).Select(x => x.Id).DefaultIfEmpty(0).Max();
            int maxOrderId = store.Customers.Concat(store.ArchivedCustomers).SelectMany(x => x.Orders ?? new System.Collections.Generic.List<Order>())
                .Select(x => x.Id).DefaultIfEmpty(-1).Max();
            IdGenerator.RestoreCounters(maxItemId, maxCustomerId, maxOrderId);
            return store;
        }
    }
}
