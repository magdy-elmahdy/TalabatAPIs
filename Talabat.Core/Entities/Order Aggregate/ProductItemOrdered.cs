using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Order_Aggregate
{
    public class ProductItemOrdered
    {
        //الديفلت لأي كلاس لو معملتلوش كونستاركتور بيكون عنده باراميتارليس كونستراكتور
        //لما بعمل كونستاكور تاني الدوت نت بتكنسل عمل ال الباراميتارليس كونستراكتور 
        // هنا في الحاله دي لازم اعممل باراميتارليس كونستراكتور بايدي عشان المايجريشن بتحتاج الباراميتارليس 
        public ProductItemOrdered()
        {
            
        }
        public ProductItemOrdered(int productId, string productName, string pictureUrl)
        {
            ProductId = productId;
            ProductName = productName;
            PictureUrl = pictureUrl;
        }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
    }
}
