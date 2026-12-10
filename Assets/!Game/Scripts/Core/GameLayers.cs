namespace ObstacleCourse.Core
{
    public static class GameLayers
    {
        public const int Ground = 6;
        public const int Pushable = 8;

        public const int GroundMask = 1 << Ground;
        public const int PushableMask = 1 << Pushable;

        public const int WalkableMask = GroundMask | PushableMask;
    }
}
