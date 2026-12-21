using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;
using UnityEngine;

public static class SupabaseApi
{
    // 수파베이스 프로젝트의 주소와 공개 키
    private const string SupabaseUrl = "https://mvhpzvfuzapvlsesqnyp.supabase.co";
    private const string SupabasePublishableKey = "sb_publishable_RA9oHHfZ792APLX40pO03w_06NQqreR";

    public static async UniTask<List<T>> GetAllAsync<T>() where T : BaseModel, new()
    {
        // 1. 수파베이스 연결
        var supabase = new Client(SupabaseUrl, SupabasePublishableKey);

        // 2. 데이터베이스로부터 T 데이터 행들 읽어오기
        var datas = await supabase.From<T>().Get();

        return datas.Models;
    }
}
