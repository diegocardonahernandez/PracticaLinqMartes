using Microsoft.Data.SqlClient;
using PracticaFinal.Models;
using System.Data;

namespace PracticaFinal.Repositories
{
    public class RepositoryPlantilla
    {
        private DataTable tablaPlantilla;
        private SqlConnection cn;
        private SqlCommand com;


        public RepositoryPlantilla()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = cn;
            string sql = "SELECT * FROM PLANTILLA";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaPlantilla = new DataTable();         
            ad.Fill(this.tablaPlantilla);
        }

        public List<Plantilla> GetPlantillas()
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable() select datos;

            List<Plantilla> plantillas= new List<Plantilla>();
    
            foreach (var row in consulta)
            {
                Plantilla plantilla = new Plantilla
                {
                    HospitalCod = row.Field<int>("HOSPITAL_COD"),
                    SalaCod = row.Field<int>("SALA_COD"),
                    EmpleadoNo = row.Field<int>("EMPLEADO_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Funcion = row.Field<string>("FUNCION"),
                    T = row.Field<string>("T"),
                    Salario = row.Field<int>("SALARIO")
                };
                    plantillas.Add(plantilla);
            }

            return plantillas;

        }

        public Plantilla GetPlantillaData(int EmpleadoNo)
        {
            var consulta = from datos in this.tablaPlantilla.AsEnumerable()
                           where datos.Field<int>("EMPLEADO_NO") == EmpleadoNo
                           select datos;

            var row = consulta.First();
            Plantilla plantilla = new Plantilla
            {
                HospitalCod = row.Field<int>("HOSPITAL_COD"),
                SalaCod = row.Field<int>("SALA_COD"),
                EmpleadoNo = row.Field<int>("EMPLEADO_NO"),
                Apellido = row.Field<string>("APELLIDO"),
                Funcion = row.Field<string>("FUNCION"),
                T = row.Field<string>("T"),
                Salario = row.Field<int>("SALARIO")
            };
            return plantilla;
        }

        public void EliminarPlantilla(int EmpleadoNo)
        {
            string sql = "DELETE FROM PLANTILLA WHERE EMPLEADO_NO=@EmpleadoNo";
            this.com.Parameters.AddWithValue("@EmpleadoNo", EmpleadoNo);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();
            this.com.Parameters.Clear();
        }

        public void Upsert(int empleadono, int hospcod, int salacod, string apellido, string funcion, string turno, int salario)
        {
            string sql = "SP_PLANTILLA_UPSERT";
            this.com.Parameters.AddWithValue("@numeroempleado", empleadono);
            this.com.Parameters.AddWithValue("@hospitalcod", hospcod);
            this.com.Parameters.AddWithValue("@salacod", salacod);
            this.com.Parameters.AddWithValue("@apellido", apellido);
            this.com.Parameters.AddWithValue("@funcion", funcion);
            this.com.Parameters.AddWithValue("@turno", turno);
            this.com.Parameters.AddWithValue("@salario", salario);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();
            this.com.Parameters.Clear();
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in this.tablaPlantilla.AsEnumerable()
                            select datos.Field<string>("FUNCION")).Distinct();
            return consulta.ToList();
        }

        public DatosPLantilla GetDatosPLantilla(string funcion)
        {
            var consulta = from data in this.tablaPlantilla.AsEnumerable()
                           where data.Field<string>("FUNCION") == funcion
                           select data;

            int max = consulta.Max(x => x.Field<int>("SALARIO"));
            int suma = consulta.Sum(x => x.Field<int>("SALARIO"));
            double media = consulta.Average(x => x.Field<int>("SALARIO"));

            DatosPLantilla datos = new DatosPLantilla
            {
                MaximoSalairo = max,
                SumaSalarial = suma,
                MediaSalarial = media
            };

            return datos;
        }

    }
}
