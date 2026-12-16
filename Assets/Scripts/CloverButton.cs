using System;
using UnityEngine.UI;

// Original sheets use separate bitmaps and offsets for each pointer state.
public sealed class CloverButton : Button
{
    public Action<int> paint;
    public Action<bool> hover;
    protected override void DoStateTransition(SelectionState state,bool instant)
    {
        int index=state switch {
            SelectionState.Pressed=>2,
            SelectionState.Highlighted or SelectionState.Selected=>1,
            _=>0
        };
        paint?.Invoke(index);
        if(isActiveAndEnabled)hover?.Invoke(index==1);
    }
}
