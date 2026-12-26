using Yarn.Unity;

[System.CodeDom.Compiler.GeneratedCode("YarnSpinner", "3.3.2.0")]
public partial class YarnVariables : Yarn.Unity.InMemoryVariableStorage, Yarn.Unity.IGeneratedVariableStorage {
    // Accessor for Bool $tea
    /// <summary>
    /// Implicitly declared in C:\Users\VICTUS\Documents\GitHub\OneiricPlaymaker\Assets\Game\Yarn\First.yarn, node First
    /// </summary>
    public bool Tea {
        get => this.GetValueOrDefault<bool>("$tea");
        set => this.SetValue<bool>("$tea", value);
    }

    // Accessor for Bool $coffee
    /// <summary>
    /// Implicitly declared in C:\Users\VICTUS\Documents\GitHub\OneiricPlaymaker\Assets\Game\Yarn\First.yarn, node First
    /// </summary>
    public bool Coffee {
        get => this.GetValueOrDefault<bool>("$coffee");
        set => this.SetValue<bool>("$coffee", value);
    }

    // Accessor for String $msg_clear_layout
    public string MsgClearLayout {
        get => this.GetValueOrDefault<string>("$msg_clear_layout");
        set => this.SetValue<string>("$msg_clear_layout", value);
    }

    // Accessor for Number $qte
    public float Qte {
        get => this.GetValueOrDefault<float>("$qte");
        set => this.SetValue<float>("$qte", value);
    }

}
