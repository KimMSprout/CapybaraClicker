// 룰렛 기록을 저장하고 불러오는 약속. 저장 형식은 구현이 정한다.
public interface IRouletteRepository
{
    void Save(IReadOnlyRoulette roulette);
    Roulette Load();
}
