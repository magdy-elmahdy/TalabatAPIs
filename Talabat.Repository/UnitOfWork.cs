using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Reposotories.Centext;
using Talabat.Repository.Data;

namespace Talabat.Repository
 {
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreContext _storeContext;
        private Hashtable _repositories;
        public UnitOfWork(StoreContext storeContext)
        {
            _storeContext = storeContext;
            //have to be initialize
            _repositories = new Hashtable();
            //كان لازم اعمل التعريف ده عشان لو معملتش كانت هتبقي بنل 
            //ProductRepo = new GenericReposotory<Product>(_storeContext);
        }
        //بترجعلي اوبجيكت من اليبو الي هديهالها 
        public IGenericReposotory<T> Repository<T>() where T : BaseEntity
        {
            var key = typeof(T).Name; //Order
            if (!_repositories.ContainsKey(key))
            {
                var repositoryType = typeof(GenericReposotory<>);

                var repositoryInstance = Activator.CreateInstance(
                    repositoryType.MakeGenericType(typeof(T)),
                    _storeContext
                );

                _repositories.Add(key, repositoryInstance);
            }

            return (IGenericReposotory<T>)_repositories[key]!;
        }

        public Task<int> CompeleteAsync()
        {
            return _storeContext.SaveChangesAsync();
            //مفيش اوتبوت بعدها بيعتمد علي الريتيرن فحطيته من غير اويت اسنك عادي
            //ولو حطيته مش هيأثر في حاجه 
        }

        public ValueTask DisposeAsync()
        {
            return _storeContext.DisposeAsync();
        }

        
    }
}
