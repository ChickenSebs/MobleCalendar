# 빌드와 실행 설정

Visual Studio에서 Windows 데스크톱 개발 환경을 준비하고 `MobleCalendar.sln`을 엽니다.

1. 새 DB가 필요하면 `schema.sql`로 구조를 준비합니다.
2. `local.settings.example.json`을 `local.settings.json`으로 복사해 DB와 메일 설정을 입력합니다.
3. 솔루션을 빌드하고 캘린더 프로그램을 실행합니다.
4. 채팅 기능을 사용할 때는 `ChatServer`도 실행합니다. 기본 TCP 포트는 `5000`이며, 클라이언트의 접속 주소는 `calendar/ChatForm.cs`에서 확인합니다.

```powershell
dotnet build MobleCalendar.sln -c Release
dotnet run --project ChatServer/ChatServer.csproj
```

GUI와 채팅 서버는 같은 공통 설정 로더를 사용합니다. `local.settings.json`은 빌드 시 실행 폴더로 복사되고 Git에서는 제외됩니다. 

## 설정 파일과 환경변수

DB 연결 문자열과 메일 계정·앱 비밀번호는 `local.settings.json`에 입력합니다. 기존 개인 설정을 덮어쓰지 않고, 기존 운영 DB에는 초기 스키마를 재실행하지 않습니다.

환경변수로 덮어쓸 수 있습니다: `MOBLECALENDAR_DB_CONNECTION`, `MOBLECALENDAR_SMTP_USERNAME`, `MOBLECALENDAR_SMTP_PASSWORD`, `MOBLECALENDAR_SMTP_FROM_ADDRESS`. 설정 파일 위치는 `MOBLECALENDAR_SETTINGS_FILE`로 지정할 수 있습니다.
