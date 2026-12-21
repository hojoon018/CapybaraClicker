using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// 수파베이스 notices 테이블의 한 행. 열 이름과 속성을 짝지어 둔다(ORM)
[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("description")] public string Description { get; set; }
}
