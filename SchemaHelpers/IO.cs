// io.cs
// This file contains generated code and will be overwritten when you rerun code generation.

using System.IO;
using System.Xml;
using System.Text;
using System.Net;
using System;

namespace Org.Sdmx.Resources.SdmxMl.Schemas.Helpers.IO
{
    public abstract class Input
    {
        public enum InputType {Reader = 0, Stream = 1, XmlDocument = 2}
        private InputType type;

        public Input(InputType t) { type = t; }
        public InputType Type { get { return type; } }
        public abstract TextReader Reader { get; }
        public abstract Stream Stream { get; }
        public abstract XmlDocument Document { get; }
        public virtual void Close() {}
		public virtual string Filename { get { return ""; } }
    };

    public class StreamInput : Input
    {
        private readonly Stream _stream;
        public StreamInput(Stream s) : base(InputType.Stream) { _stream = s; }

        public override Stream Stream { get { return _stream;} }
        public override TextReader Reader { get {throw new System.Exception("This is not a reader"); } }
        public override XmlDocument Document { get {throw new System.Exception("This is not an XML Dom tree"); } }
        public override void Close() {_stream.Close();}
		public static StreamInput createInput(string url) 
        { 
            String u = url.Trim();

            if (u.IndexOf(':') > 1)
                return new UrlInput(u);
            return new FileInput(u);
        }
    };

    public class FileInput : StreamInput
    {
        private readonly string _filename;
        public FileInput(string f) : base(System.IO.File.OpenRead(f)) { _filename = f; }

        public override string Filename { get { return _filename; } }
    };
	
	public class UrlInput : StreamInput
    {
        private string url;
        public UrlInput(string u) : base(System.Net.WebRequest.Create(u).GetResponse().GetResponseStream()) { url = u; }
        public override string Filename { get { return url; } }
    }

    public class ReaderInput : Input
    {
        private readonly TextReader _reader;
        public ReaderInput(TextReader r) : base(InputType.Reader)
        {
            _reader = r;
        }

        public override Stream Stream { get { throw new System.Exception("This is not a stream"); } }
        public override TextReader Reader { get { return _reader; } }
        public override XmlDocument Document { get { throw new System.Exception("This is not an XML Dom tree"); } }
        public override void Close() {_reader.Close();}
    };

    public class StringInput : ReaderInput
    {
        private string content;
        public StringInput(string c) : base(new System.IO.StringReader(c))
        {
            content = c;
        }

        public string Content { get { return content; } }
    };

    public class DocumentInput : Input
    {
        private readonly XmlDocument _document;
        public DocumentInput(XmlDocument d) : base(InputType.XmlDocument) { _document = d; }

        public override TextReader Reader { get { throw new System.Exception("This is not a reader"); } }
        public override Stream Stream { get { throw new System.Exception("This is not a stream"); } }
        public override XmlDocument Document { get { return _document; } }
    };

    public abstract class Output
    {
        public enum OutputType {Writer = 0, Stream = 1, XmlDocument = 2}
        public OutputType type;

        public Output(OutputType t) { type = t; }
        public OutputType Type { get { return type; } }
        public abstract TextWriter Writer { get; }
        public abstract Stream Stream { get; }
        public abstract XmlDocument Document { get; }
        public virtual void Close() {}
    };

    public class StreamOutput : Output
    {
        private Stream _stream = null;
        private readonly System.IO.FileMode _filemode =System.IO.FileMode.Create;
        protected string Filename = null;
            
        public StreamOutput(Stream s) : base(OutputType.Stream) { _stream = s; }
        public StreamOutput(string f, System.IO.FileMode fm) : base(OutputType.Stream) { Filename = f; _filemode = fm; }

        public override Stream Stream 
        { 
            get 
            { 
                if (_stream == null) _stream = new FileStream(Filename, _filemode);
                return _stream; 
            } 
        }
        
        public override TextWriter Writer { get { throw new System.Exception("This is not a writer"); } }
        public override XmlDocument Document { get { throw new System.Exception("This is not an XML Dom tree"); } }
        public override void Close() {_stream.Close();}
    };

   public class FileOutput : StreamOutput
    {
        public FileOutput(string f) : this(f, System.IO.FileMode.Create) {}
        public FileOutput(string f, System.IO.FileMode fm) : base(f, fm) {}
        public string Fielname { get { return Filename; } }
    };

    public class WriterOutput : Output
    {
        private readonly TextWriter _writer;
        public WriterOutput(TextWriter w) : base (OutputType.Writer) { _writer = w; }

        public override Stream Stream { get { throw new System.Exception("This is not a stream"); } }
        public override TextWriter Writer { get { return _writer; } }
        public override XmlDocument Document { get { throw new System.Exception("This is not an XML Dom tree"); } }
        public override void Close() {_writer.Close();}
    };

    public class StringOutput : WriterOutput
    {
        private readonly StringBuilder _content;
        public StringOutput(StringBuilder s) : base (new System.IO.StringWriter(s)) { _content = s; }

        public StringBuilder Content { get { return _content; } }
    };

    public class DocumentOutput : Output
    {
        private readonly XmlDocument _document;
        public DocumentOutput(XmlDocument d) : base(OutputType.XmlDocument) { _document = d; }

        public override Stream Stream { get { throw new System.Exception("This is not a stream"); } }
        public override TextWriter Writer { get { throw new System.Exception("This is not a writer"); } }
        public override XmlDocument Document { get { return _document; } }
    };
}
