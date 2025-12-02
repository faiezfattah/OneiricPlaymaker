```c#
Theater
    .Root("Home")
    .AddStage("Stage1")
    .AddCue(new Que())
    .SwitchAsync();

Theater
    .RootStage("Home")
    .AddSideStage("Home2")
    .Switch();

Theater
    .SwitchRoot("Home");

// filled with the target load operation
// the root to be loaded, stages, and cue for the current switch operation
class TheaterContext {
    root
    stages[]
    cue[]
}

// use the context
var ctx = Theater.GetContext();

interface IITheaterListener {
    // when current scene unloading
    public UniTask OnStageUnload(TheaterContext ctx) {
        // are we allowed to modify ctx?
    }
    // after the scene loaded
    public UniTask OnStageLoad(TheaterContext ctx) {

    }
}
```