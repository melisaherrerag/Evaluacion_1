namespace Evaluacion_1.Back
{

    public interface IPersona
    {
        int Id { get; set; }
        string DNI { get; set; }
        string Nombre { get; set; }
        void MostrarInformacion();
    }
    public class Persona: IPersona
    {
        public int Id { get; set; }
        public string DNI { get; set; }
        public string Nombre { get; set; }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"ID: {Id}, DNI: {DNI}, Nombre: {Nombre}");
        }
    }
}
