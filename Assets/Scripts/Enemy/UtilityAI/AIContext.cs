namespace Enemy.UtilityAI
{
    public class AIContext
    {
        public EnemyController enemy;
        public float currentHealth;
        public float distanceToPlayer;
        public bool isPlayerVisible;
        public bool isReloading;
        public bool isNearShoots;
        public float detectionRange;
        public float maxHealth;
        public bool isPlayerInFireRange;


        public override string ToString()
        {
            return $"Current health: {currentHealth} / " +
                   $"Distance to player {distanceToPlayer} / " +
                   $"Is player visible? {isPlayerVisible} /" +
                   $"Is reloading? {isReloading} /" +
                   $"Is near shoots? {isNearShoots} /" +
                   $"Is player in fire range {isPlayerInFireRange} /"
                   ;
        }
    }
}