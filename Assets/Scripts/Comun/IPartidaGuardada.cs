// Permite que el menú lea el progreso desde el guardado del equipo.
public interface IPartidaGuardada
{
    bool TryRead(out string sceneName, out int health, out int score);
}
