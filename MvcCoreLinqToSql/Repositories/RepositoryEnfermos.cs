using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private DataTable tablaEnfermos;
        private SqlConnection cn;
        private SqlCommand com;

        public RepositoryEnfermos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = cn;
            string sql = "SELECT * FROM ENFERMO";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEnfermos = new DataTable();
            ad.Fill(this.tablaEnfermos);
        }

        public List<Enfermo> GetEnfermos()
        {
            var consulta = from datos in this.tablaEnfermos.AsEnumerable() select datos;
            List<Enfermo> enfermos = new List<Enfermo>();

            foreach(var row in consulta)
            {
                Enfermo enfermo = new Enfermo
                {
                    Inscripcion = row.Field<string>("INSCRIPCION"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Direccion = row.Field<string>("DIRECCION"),
                    FechaNacimineto = row.Field<DateTime>("FECHA_NAC"),
                    S = row.Field<string>("S"),
                    Nss = row.Field<string>("NSS")         
                };
                enfermos.Add(enfermo);
            }
            return enfermos;
        }

        public Enfermo GetEnfermoDetails(string inscripcion)
        {
            var consulta = from datos in this.tablaEnfermos.AsEnumerable()
                           where datos.Field<string>("INSCRIPCION") == inscripcion
                           select datos;

            var row = consulta.First();
            Enfermo enfermo = new Enfermo
            {
                Inscripcion = row.Field<string>("INSCRIPCION"),
                Apellido = row.Field<string>("APELLIDO"),
                Direccion = row.Field<string>("DIRECCION"),
                FechaNacimineto = row.Field<DateTime>("FECHA_NAC"),
                S = row.Field<string>("S"),
                Nss = row.Field<string>("NSS")
            };
            
            return enfermo;
        }

        public void EliminarEnfermo(string inscripcion)
        {
            var sql = "DELETE FROM ENFERMO WHERE INSCRIPCION=" + inscripcion;
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
        }

    }
}
