namespace SistemaExpertoSIEM
{
    public class Regla
    {
        public string[] Condiciones { get; set; }
        public string Conclusion { get; set; }

        public Regla(string[] condiciones, string conclusion)
        {
            Condiciones = condiciones;
            Conclusion = conclusion;
        }
    }
}
