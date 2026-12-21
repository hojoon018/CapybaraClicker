using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 수파베이스 notices 테이블에서 공지를 읽어 Notice로 바꾸는 저장소
public class SupabaseNoticeRepository : INoticeRepository
{
    public async UniTask<List<Notice>> LoadAllAsync()
    {
        // 1. 수파베이스에서 공지 행을 모두 읽는다
        List<NoticeDTO> dtos = await SupabaseApi.GetAllAsync<NoticeDTO>();

        // 2. 행마다 Notice로 바꾼다. 쓸 수 없는 행은 경고를 남기고 건너뛴다
        var notices = new List<Notice>(dtos.Count);
        foreach (NoticeDTO dto in dtos)
        {
            if (!Enum.TryParse(dto.Type, out NoticeType type))
            {
                Debug.LogWarning($"공지 {dto.Id}의 종류 '{dto.Type}'를 알 수 없어 건너뜁니다.");
                continue;
            }

            try
            {
                notices.Add(new Notice(dto.Id, type, dto.Title, dto.Description));
            }
            catch (ArgumentException e)
            {
                Debug.LogWarning(e.Message);
            }
        }

        // 3. 번호가 큰(최근) 공지가 위에 오도록 정렬한다
        notices.Sort((a, b) => b.Id.CompareTo(a.Id));
        return notices;
    }
}
