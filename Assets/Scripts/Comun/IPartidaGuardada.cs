// Conecta el menú con el sistema de guardado de la partida.
public interface IPartidaGuardada
{
    bool TryGetScene(out string sceneName);
    bool TryRestore(out string sceneName);
    void PrepareNewGame(string firstLevel);
}
