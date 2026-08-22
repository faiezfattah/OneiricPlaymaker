using System;
using UnityEngine;

#nullable enable
namespace Oneiric.Playmaker.Core {
    public interface IDraggableVisitor {
        public DragResult? Visit(IDraggableVisitable visitable, Transform source);
    }
    public interface IDraggableVisitable {}
    public interface IDraggableVisitable<T> : IDraggableVisitable {
        DragResult? Accept(T visitor, Transform source);
    }
    public struct DragResult {
        public readonly Action? onLeave;
        public readonly Action? onArrive;

        public DragResult(
            Action? onLeave = null,
            Action? onArrive = null
            ) {

            this.onLeave = onLeave;
            this.onArrive = onArrive;
        }
    }
}