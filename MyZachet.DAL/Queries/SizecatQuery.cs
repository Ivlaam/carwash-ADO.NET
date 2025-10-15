using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyZachet.DAL.Queries
{
    internal class SizecatQuery
    {
        public const string AddSizecat =
            """
            INSERT INTO public."Sizecat"(
            sizecat, sizecatcomment)
            VALUES (@sizecat, @sizecatcomment)
            RETURNING "id";
            """;
        public const string GetAllSizes =
            """
            SELECT id, sizecat, sizecatcomment
            FROM public."Sizecat";
            """;
    }
}
