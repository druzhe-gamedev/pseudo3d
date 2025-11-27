namespace Pseudo3d.Engine.Components
{
    abstract class Component
    {
        public bool IsEnabled { get; set; }
        public Gameobject Gameobject { get; protected set; }

        public Component(Gameobject gameobject) => Gameobject = gameobject;
    }
}
