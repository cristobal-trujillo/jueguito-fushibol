namespace JueguitoFushibol.Core
{
    /// <summary>Medidas reglamentarias en metros. No depende de Unity.</summary>
    public static class PitchSpec
    {
        public const float Length = 60f;
        public const float Width = 40f;
        public const float GoalWidth = 6f;
        public const float GoalHeight = 2f;
        public const float PenaltyAreaWidth = 24f;
        public const float PenaltyAreaDepth = 9f;
        public const float GoalAreaWidth = 12f;
        public const float GoalAreaDepth = 3f;
        public const float PenaltySpotDistance = 9f;
        public const float CenterCircleRadius = 6f;
        public const float OffsideLineDistance = 12f;
        public const float BallCircumference = 0.64f;
        public const float BallMass = 0.37f;

        public static float BallRadius => BallCircumference / (2f * (float)System.Math.PI);
    }
}
