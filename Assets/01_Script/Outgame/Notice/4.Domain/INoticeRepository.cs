using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 공지 목록을 불러오는 약속. 어디서 불러올지는 구현이 정한다
public interface INoticeRepository
{
    UniTask<List<Notice>> LoadAllAsync();
}
