using MySql.Data.MySqlClient;

namespace tap // 회원가입 폼과 동일한 네임스페이스
{
    public static class DBHelper
    {
        // 공통 로컬 설정에서 DB 연결 정보를 읽습니다.
        private static string connectionString =
    MobleCalendar.Configuration.ProjectSettings.DatabaseConnectionString;

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}