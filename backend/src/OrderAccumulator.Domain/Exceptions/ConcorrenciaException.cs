namespace OrderAccumulator.Domain.Exceptions
{
    public sealed class ConcorrenciaException : Exception
    {
        public ConcorrenciaException()
        {
        }

        public ConcorrenciaException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
