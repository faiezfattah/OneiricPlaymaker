using System.Text;
using Yarn;
using Yarn.Unity;

namespace Oneiric.Yarnball {
    public class YarnLineResolver {
        Dialogue _dialogue;
        public Program Program;
        ILineProvider _provider;
        public YarnLineResolver(Program program, ILineProvider provider, IVariableStorage variableStorage) {
            Program = program;
            _provider = provider;
            _dialogue = new Dialogue(variableStorage);
        }
        public string GetFirstText(string nodeGroupName) {
            var sb = new StringBuilder();

            _dialogue.LineHandler = line => sb.AppendLine(_provider.GetLocalizedLineAsync(line, default).GetAwaiter().GetResult().Text.Text);
            _dialogue.SetNode(nodeGroupName);

            _dialogue.Continue();

            _dialogue.Stop();
            _dialogue.LineHandler = null;
            
            return sb.ToString().TrimEnd();
        }
        public string GetWholeText(string nodeGroupName) {
            var sb = new StringBuilder();

            _dialogue.LineHandler = line => sb.AppendLine(_provider.GetLocalizedLineAsync(line, default).GetAwaiter().GetResult().Text.Text);
            _dialogue.SetNode(nodeGroupName);
            
            while (_dialogue.IsActive)
            {
                _dialogue.Continue();
            }

            _dialogue.LineHandler = null;
            return sb.ToString().TrimEnd();
        }
    }
}