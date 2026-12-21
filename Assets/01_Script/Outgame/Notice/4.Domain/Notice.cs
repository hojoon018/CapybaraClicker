using System;

// 공지 한 건. 번호, 종류, 제목, 내용을 들고 만든 뒤에는 바뀌지 않는다
public class Notice
{
    public long Id { get; }
    public NoticeType Type { get; }
    public string Title { get; }
    public string Description { get; }

    public Notice(long id, NoticeType type, string title, string description)
    {
        // 제목이 비어 있으면 목록에 보일 수 없으므로 막는다
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException($"공지 {id}의 제목이 비어 있습니다.", nameof(title));
        }

        // 값을 기억한다. 내용은 비어 있어도 된다
        Id = id;
        Type = type;
        Title = title;
        Description = description ?? string.Empty;
    }
}
