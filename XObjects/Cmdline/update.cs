using S = global::System;
using IO = global::System.IO;
using T = global::System.Text;

namespace XObjectsGenerator
{
    internal class Update: S.IDisposable
    {
        private readonly IO.MemoryStream stream = new IO.MemoryStream();

        private readonly string filename;

        private readonly T.Encoding encoding;

        public readonly IO.TextWriter Writer;

        public Update(string filename, T.Encoding encoding)
        {
            this.filename = filename;
            this.encoding = encoding;
            Writer = new IO.StreamWriter(stream, encoding);
        }

        public bool Close()
        {
            Writer.Close();
            var memoryString = new IO.StreamReader(
                    new IO.MemoryStream(stream.ToArray()), encoding).
                ReadToEnd();
            var fileString = "";
            using (var file = new IO.FileStream(
                filename, IO.FileMode.OpenOrCreate))
            {
                using (var fileReader = new IO.StreamReader(file))
                {
                    fileString = fileReader.ReadToEnd();
                }
            }
            if (memoryString != fileString)
            {
                using (
                    var file = 
                        new IO.FileStream(filename, IO.FileMode.Create))
                {
                    using (
                        var fileWriter = 
                            new IO.StreamWriter(file, encoding))
                    {
                        fileWriter.Write(memoryString);
                        file.SetLength(file.Position);
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        #region IDisposable Members

        public void Dispose()
        {
            Close();
        }

        #endregion
    }
}
