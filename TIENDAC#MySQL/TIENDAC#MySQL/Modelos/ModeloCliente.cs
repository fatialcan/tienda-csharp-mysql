using System;

namespace TIENDAC_MySQL.Modelos
{
    /// <summary>
    /// Modelo que representa la entidad Cliente dentro del sistema.
    /// Contiene las propiedades necesarias para almacenar la información
    /// personal básica de un cliente registrado.
    /// 
    /// Esta clase forma parte de la capa de modelos (capa de datos),
    /// y se utiliza para el transporte de información entre el sistema
    /// y la base de datos.
    /// </summary>
    internal class ModeloCliente
    {
        // --- Campos privados que almacenan los valores del cliente ---
        int idCliente;
        string nombres;
        string apPaterno;
        string apMaterno;

        /// <summary>
        /// Identificador único del cliente (llave primaria en la base de datos).
        /// </summary>
        public int IdCliente
        {
            get => idCliente;
            set => idCliente = value;
        }

        /// <summary>
        /// Nombre o nombres del cliente.
        /// </summary>
        public string Nombres
        {
            get => nombres;
            set => nombres = value;
        }

        /// <summary>
        /// Apellido paterno del cliente.
        /// </summary>
        public string ApPaterno
        {
            get => apPaterno;
            set => apPaterno = value;
        }

        /// <summary>
        /// Apellido materno del cliente.
        /// </summary>
        public string ApMaterno
        {
            get => apMaterno;
            set => apMaterno = value;
        }
    }
}

