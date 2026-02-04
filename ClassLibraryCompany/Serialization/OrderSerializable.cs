using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibraryCompany.Serialization
{
    [Serializable]
    public class OrderSerializable//упрощенная версия моего класса order, так как класс order хранит в себе ссылки на объекты других классов(customer и product), а при сериализации ссылки на эти объекты я не могу сохранять, при следующем запуске ячейки памяти будут другие и это не сохранится, поэтому в этой упрощенной версии для сериализации я работаю с id
    { 
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public int Count { get; set; } = 0;
        public DateTime Date { get; set; } = DateTime.Today;//дата заказа
    }
}
