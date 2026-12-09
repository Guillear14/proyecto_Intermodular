using di.proyecto.clase._2026.Datos.Repositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyectoDefinitivo.Servicios.Interfaces
{
    public interface IGenericService<T> : IGenericRepository<T> where T : class
    {
    }
}
