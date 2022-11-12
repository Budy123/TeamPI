public abstract class EnemyState
{
    public abstract void BeginState(Enemy _enemy);
    public abstract void EndState(Enemy _enemy);
    public abstract void EnemyUpdate(Enemy _enemy);
}