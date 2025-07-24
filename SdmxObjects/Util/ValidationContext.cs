using System;
using System.Collections.Generic;
using System.Threading;

namespace Org.Sdmxsource.Sdmx.SdmxObjects.Util
{
    public class ValidationContext : IDisposable
    {
        private static readonly AsyncLocal<Stack<bool>> _context = new AsyncLocal<Stack<bool>>();
        private bool disposedValue;


        public ValidationContext(bool validate)
        {
            if (_context.Value == null)
            {
                _context.Value = new Stack<bool>();
            }
            _context.Value.Push(validate);
        }

        public static bool ShouldValidate()
        {
            if (_context?.Value == null || _context.Value.Count == 0)
            {
                return true;
            }

            return _context.Value.Peek();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    if (_context?.Value != null)
                    {
                        _context.Value.Pop();
                    }
                }

                disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

    }
}