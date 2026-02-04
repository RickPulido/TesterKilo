namespace ModuloMig.Modelo
{
    /// <summary>
    /// Representa un override de permisos para un usuario específico en un módulo.
    /// Override: -1 = Denegar, 0 = Heredar, 1 = Permitir
    /// </summary>
    public class ModuleUserOverride
    {
        public string ButtonName { get; set; }
        public string EmpId { get; set; }
        public int Override { get; set; }
    }
}
