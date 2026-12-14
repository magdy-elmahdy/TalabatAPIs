using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Spacifications;

namespace Talabat.Core.Reposotories.Centext
{
    public interface IGenericReposotory<T> where T : class
    {
        Task<T?> getAsync(int Id);
        Task<IReadOnlyList<T>> getAllAsync();

        Task<T?> getWithSpectAsync(ISpacifications<T> Spect);
        Task<IReadOnlyList<T>> getAllWithSpectAsync(ISpacifications<T> Spect);
        Task<int> GetCountAsync(ISpacifications<T> Spect);
        //مش محتاج اعملهم اسينك بعمل الاضافه بس كده في لو عايز اخلي البرايمري كيري بتبع باترن معين في الكتابه غير كده كله من غير اسينك عادي 
        Task AddAsync(T entity);
        void Add(T entity);
        void Remove(T entity);
        void Update(T entity);


    }
}
