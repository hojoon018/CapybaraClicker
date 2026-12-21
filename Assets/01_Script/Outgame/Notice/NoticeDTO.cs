using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;


// ORM 기법

[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
}
