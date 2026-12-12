using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Reposotories.Centext;

namespace Talabat.Core
{
    public interface IUnitOfWork:IAsyncDisposable
    {
        //بترجعلي اوبجيكت من اليبو الي هديهالها 
        IGenericReposotory<T> Repository<T>() where T : BaseEntity;
        //بحاكي الديبي كنتيكست
        //بعمل المفروض بروب لكل ريبو 
        // فبختصر ده واعمل ميثود جينرايك 
        //public IGenericReposotory<Product> ProductRepo { get; set; }
        //public IGenericReposotory<Order> OrderRepo { get; set; }
        //public IGenericReposotory<OrderItem> OrderItemRepo { get; set; }

        //بحفظ التغيرات هنا بترجع عدد ال روز الي حصلها افيكت 
        Task<int> CompeleteAsync();
    }
}
