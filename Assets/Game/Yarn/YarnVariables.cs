using Yarn.Unity;

[System.CodeDom.Compiler.GeneratedCode("YarnSpinner", "3.3.2.0")]
public partial class YarnVariables : Yarn.Unity.InMemoryVariableStorage, Yarn.Unity.IGeneratedVariableStorage {
    // Accessor for Number $qte
    public float Qte {
        get => this.GetValueOrDefault<float>("$qte");
        set => this.SetValue<float>("$qte", value);
    }

    // Accessor for String $choice
    public string Choice {
        get => this.GetValueOrDefault<string>("$choice");
        set => this.SetValue<string>("$choice", value);
    }

}
