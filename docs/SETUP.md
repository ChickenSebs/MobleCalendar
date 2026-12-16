# 로컬 실행 설정

포트폴리오용 README는 별도로 작성할 예정입니다. 이 문서는 실행 설정만 안내합니다.

1. `MobleCalendar.sln`을 Visual Studio에서 엽니다. 기존 .NET 6 Windows Forms 환경과 MySQL을 사용합니다.
2. 새 환경에서는 `local.settings.example.json`을 프로젝트 루트의 `local.settings.json`으로 복사합니다.
3. DB 연결 문자열과 메일 발송용 계정·앱 비밀번호를 입력합니다. 기존 로컬 설정 파일이 있으면 덮어쓰지 않습니다.
4. 새 DB가 필요하면 `schema.sql`로 구조를 준비합니다. 기존 운영 DB에는 임의로 재실행하지 않습니다.
5. 빌드하면 로컬 설정이 각 실행 파일 폴더에 복사됩니다. GUI와 ChatServer는 같은 설정을 읽습니다.

`local.settings.json`은 Git에서 제외됩니다. 공개 저장소에는 예시 파일만 포함하세요.

환경변수로 덮어쓸 수도 있습니다: `MOBLECALENDAR_DB_CONNECTION`, `MOBLECALENDAR_SMTP_USERNAME`,
`MOBLECALENDAR_SMTP_PASSWORD`, `MOBLECALENDAR_SMTP_FROM_ADDRESS`.
설정 파일 위치는 `MOBLECALENDAR_SETTINGS_FILE`로 지정할 수 있습니다.
메일 서버·포트·메시지 내용은 기존 코드 설정을 유지했습니다.
