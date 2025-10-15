using MyZachet.Core;
using MyZachet.Core.DTOs;
using MyZachet.DAL.Queries;
using Npgsql;

namespace MyZachet.DAL
{
    public class CarRepository
    {
        public int AddSizecat(SizecatDTO sizecat)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(SizecatQuery.AddSizecat, connection);
                command.Parameters.Add(new NpgsqlParameter("@sizecat", sizecat.Sizecat));
                command.Parameters.Add(new NpgsqlParameter("@sizecatcomment", sizecat.Sizecatcomment));

                int Id = (int)command.ExecuteScalar()!;

                return Id;
            }
        }

        public int AddCarmodel(CarmodelDTO carmodel)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(CarmodelQuery.AddCar, connection);
                command.Parameters.Add(new NpgsqlParameter("@manufacturer", carmodel.Manufacturer));
                command.Parameters.Add(new NpgsqlParameter("@model", carmodel.Model));
                command.Parameters.Add(new NpgsqlParameter("sizecatid", carmodel.Sizecatid));

                int Id = (int)command.ExecuteScalar()!;

                return Id;
            }
        }
        public List<SizecatDTO> GetAllSizes()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(SizecatQuery.GetAllSizes, connection);

                NpgsqlDataReader reader = command.ExecuteReader();

                List<SizecatDTO> sizes = new List<SizecatDTO>();

                while (reader.Read())
                {
                    SizecatDTO size = new SizecatDTO()
                    {
                        Id = reader.GetInt32(0),
                        Sizecat = reader.GetString(1),
                        Sizecatcomment = reader.GetString(2)
                    };

                    sizes.Add(size);
                }

                return sizes;
            }
        }
        public CarmodelDTO GetCarById(int id)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(CarmodelQuery.GetCarById, connection);
                command.Parameters.Add(new NpgsqlParameter("@id", id));

                NpgsqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();

                    CarmodelDTO car = new CarmodelDTO()
                    {
                        Id = reader.GetInt32(0),
                        Model = reader.GetString(1),
                        Manufacturer = reader.GetString(2),
                        Sizecatid = reader.GetInt32(3)
                    };

                    return car;
                }
                else
                {
                    throw new Exception($"Модели с Id={id} не существует");
                }
            }
        }
        public void UpdateCar(CarmodelDTO car)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(CarmodelQuery.UpdateCar, connection);
                command.Parameters.Add(new NpgsqlParameter("@id", car.Id));
                command.Parameters.Add(new NpgsqlParameter("@name", car.Manufacturer));
                command.Parameters.Add(new NpgsqlParameter("@volume", car.Model));
                command.Parameters.Add(new NpgsqlParameter("@volume", car.Sizecatid));

                int n = command.ExecuteNonQuery();

                if (n == 0)
                {
                    throw new ArgumentOutOfRangeException($"Модели с Id={car.Id} не существует");
                }
            }
        }
        public List<CarmodelDTO> GetAllCarsWithSize()
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(CarmodelQuery.GetAllCarsWithSize, connection);
                //command.Parameters.Add(new NpgsqlParameter("@id", id));

                NpgsqlDataReader reader = command.ExecuteReader();

                List<CarmodelDTO> cars = new List<CarmodelDTO>();

                while (reader.Read())
                {
                    int index = -1;
                    for (int i = 0; i < cars.Count; i++)
                    {
                        if (cars[i].Id == reader.GetInt32(0))
                        {
                            index = i;
                            break;
                        }
                    }

                    CarmodelDTO crnt;

                    if (index == -1)
                    {
                        CarmodelDTO car = new CarmodelDTO() // C.id, C.manufacturer, C.model, S.sizecat, S.sizecatcomment
                        {
                            Id = reader.GetInt32(0),
                            Manufacturer = reader.GetString(1),
                            Model = reader.GetString(2),
                            Sizecatid = reader.GetInt32(3)
                        };
                        crnt = car;
                        cars.Add(car);
                    }
                    else
                    {
                        crnt = cars[index];
                    }

                    SizecatDTO size = new SizecatDTO()
                    {
                        Sizecat = reader.GetString(4),
                        Sizecatcomment = reader.GetString(5),
                    };

                    crnt.Sizecats.Add(size);
                }

                return cars;
            }
        }
        public void DeleteCar(int id)
        {
            using (NpgsqlConnection connection = new NpgsqlConnection(_Settings.ConnectionString))
            {
                connection.Open();

                NpgsqlCommand command = new NpgsqlCommand(CarmodelQuery.DeleteCar, connection);
                command.Parameters.Add(new NpgsqlParameter("@id", id));

                int n = command.ExecuteNonQuery();

                if (n == 0)
                {
                    throw new ArgumentOutOfRangeException($"Продукта с Id={id} не существует");
                }
            }
        }
    }
}
