using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEmpleados
    {
        //SOLO TENDREMOS UNA TABLA A NIVEL DE CLASE PARA NUESTRAS CONSULTAS
        private DataTable tablaEmpleados;

       public RepositoryEmpleados()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
            string sql = "SELECT * FROM EMP";
                //CREAMOS EL ADAPTADOR PUENTE ENTRE SQL SERVER Y LINQ
                SqlDataAdapter ad = new SqlDataAdapter(sql,connectionString);
            this.tablaEmpleados = new DataTable();
                //TREAEMOS LOS DATOS PARA LINQ
            ad.Fill(this.tablaEmpleados);                
        }

        //METODO PARA RECUPERAR TODOSLOS EMPLEADOS

        public List<Empleado> GetEmpleados()
        {
            //LAS CONSULTAS SE ALAMCENAN EN GENERICOS(var)
            var consulta = from datos in this.tablaEmpleados.AsEnumerable() select datos;

            //AHORA MISMO TENEMOS DENTRO DE CONSULTA LA INFORMACIÓN DE LOS EMPLEADOS
            //LOS DATOS VIENEN EN FORMATO TABLA, CADA ELEMENTO DE UNA TABLA ES UNA FILA (DataRow)
            //DEBEMOS RECORRER AS FILAS, EXTRAERLAS Y CONVERTIRLAS
            //A NUESTRO MODEL
            List<Empleado> empleados = new List<Empleado>();
            //RECORREMOS CADA FILA DE LA COLUMNA
            foreach (var row in consulta)
            {
                //PARA EXTRAER DATOS DE UN DATA ROW
                //Data.Row.Field<tipodato>("COLUMNA")
                Empleado emp = new Empleado();
                emp.IdEmpleado = row.Field<int>("EMP_NO");
                emp.Apellido = row.Field<string>("APELLIDO");
                emp.Oficio = row.Field<string>("OFICIO");
                emp.Salario = row.Field<int>("SALARIO");
                emp.IdDepartamento = row.Field<int>("DEPT_NO");
                empleados.Add(emp);
            }

            return empleados;

        }

        public Empleado FindEmpleado(int idEmpleado)
        {
            //FILTRAMOS NUESTRA CONSULTA
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<int>("EMP_NO") == idEmpleado
                           select datos;
            //NOSOTROS SABEMOS QUE ESTA CONSULTA DEVUELVE UNA FILA
            //PERO LINq SIEMPRE DEVLUEVE UN CONJUNTO
            //DENTRO DE ESTE CINJUNTO TENEMOS METODOS LAMBDA PARA HACER COSITAS
            //POR EJEMPLO, PRODIAMOS CONTAR, PODRIAMOS SABER EL MAXIMO O RECUPERAR EL PRIMER ELEMENTO CONJUNTO


            var row = consulta.First();
            Empleado emp = new Empleado();
            emp.IdEmpleado = row.Field<int>("EMP_NO");
            emp.Apellido = row.Field<string>("APELLIDO");
            emp.Oficio = row.Field<string>("OFICIO");
            emp.Salario = row.Field<int>("SALARIO");
            emp.IdDepartamento = row.Field<int>("DEPT_NO");
            return emp;
        }

        public List<Empleado> GetEmpleadosOficioSalario(string oficio, int salario)
        {
            var consulta = from datos in
                               this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio
                           && datos.Field<int>("SALARIO") >= salario
                           select datos;

            if(consulta.Count() == 0)
            {
                //SIEMPRE DEVOLVEMOS NULL
                return null;
            }
            else
            {
                List<Empleado> empleados = new List<Empleado>();
                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    {
                        IdEmpleado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO")
                    };
                    empleados.Add(emp);
                }
                return empleados;
            }           
        }

        public ResumenEmpleados GetEmpleadosOficio(string oficio)
        {
            var consulta = from datos in this.tablaEmpleados.AsEnumerable()
                           where datos.Field<string>("OFICIO") == oficio
                           select datos;

            //QUIERO ORDENAR EMPLEADOS POR SU SALARIO
            //SI NO EXISTEN REGISTROS QUIERO CONTROLARLO
            if (consulta.Count() == 0) {
                return null;
            }
            else
            {
                int personas = consulta.Count();
                consulta.OrderBy(z => z.Field<int>("SALARIO"));
                int maximo = consulta.Max(x => x.Field<int>("SALARIO"));
                double media = consulta.Average(x => x.Field<int>("SALARIO"));
                List<Empleado> empleados = new List<Empleado>();
                foreach (var row in consulta)
                {
                    Empleado emp = new Empleado
                    {
                        IdEmpleado = row.Field<int>("EMP_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Oficio = row.Field<string>("OFICIO"),
                        Salario = row.Field<int>("SALARIO"),
                        IdDepartamento = row.Field<int>("DEPT_NO")
                    };
                    empleados.Add(emp);
                }
                ResumenEmpleados model = new ResumenEmpleados();
                model.Personas = personas;
                model.MaximoSalario = maximo;
                model.MediaSalarial = media;
                model.Empleados = empleados;
                return model;
            }
        
        }

        public List<string> GetOficios()
        {
            var consulta = (from datos in this.tablaEmpleados.AsEnumerable()
                            select datos.Field<string>("OFICIO")).Distinct();

            return consulta.ToList();

        }

    }
}
