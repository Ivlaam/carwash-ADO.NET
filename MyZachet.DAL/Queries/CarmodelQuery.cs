using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MyZachet.DAL.Queries
{
    internal class CarmodelQuery
    {
        public const string AddCar =
            """
            INSERT INTO public."Carmodel"(
            manufacturer, model, sizecatid)
            VALUES(@manufacturer, @model, @sizecatid)
            RETURNING "id";
            """;
        public const string GetAllCarsWithSize =
            """
            SELECT
            C.id, C.manufacturer, C.model, C.sizecatid, S.sizecat, S.sizecatcomment
            FROM public."Carmodel" AS C
            JOIN public."Sizecat" AS S ON C.sizecatid= S.id;
            """;
        public const string GetCarById =
            """
            SELECT id, manufacturer, model, sizecatid
            FROM public."Carmodel"
            WHERE "id"=@id;
            """;
        public const string UpdateCar =
            """
            UPDATE public."Carmodel"
            SET manufacturer=@manufacturer, model=@model, sizecatid=@sizecatid
            WHERE id=@id;
            """;
        public const string DeleteCar =
            """
            DELETE FROM public."Carmodel"
            WHERE id=@id;
            """;
    }
}
