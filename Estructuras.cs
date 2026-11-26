namespace SistemaExpedienteschorrillos
{
    public struct Usuario
    {
        public string Nombre;
        public string Clave;
        public string Rol;
    }

    public struct Expediente
    {
        public string Codigo;
        public string Dni;
        public string Nombres;
        public string TipoDoc;
        public string Asunto;
        public string Fecha;
    }
}