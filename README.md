# MobleCalendar

**개인 일정과 팀 일정을 함께 관리하는 Windows 데스크톱 프로그램**

달력에 일정을 기록하고, 시간표·플래너·다이어리로 하루를 정리하며, 공유 캘린더에서는 구성원과 일정을 나누고 채팅할 수 있도록 구현했습니다. C# Windows Forms 클라이언트, MySQL 저장소, 별도 TCP 채팅 서버로 구성됩니다.

## 일정에 따라 달라지는 작업 공간

| 작업 | 제공하는 기능 | 주요 코드 |
| --- | --- | --- |
| 날짜 중심 일정 관리 | 달력, 일정 작성·수정, 반복 일정, 카테고리·색상, 검색 | `CalendarControl`, `CreateForm/` |
| 하루 계획과 기록 | 플래너, 시간별 계획, 다이어리 | `PlannerControl`, `DiaryControl` |
| 정기 일정 확인 | 시간표와 D-day·알림 | `Timetable`, `DdayAlarmForm`, `AlarmManager` |
| 팀 일정 협업 | 공유 캘린더 생성·참여, 구성원 관리, 일정 권한 처리 | `SharedCalendarRepository`, 공유 캘린더 폼 |
| 일정에 관한 대화 | 공유 캘린더별 채팅과 대화 이력 조회 | `ChatForm`, `ChatServer` |
| 계정 관리 | 회원가입·로그인, 마이페이지, 초대 메일, 프리미엄 상태 처리 화면 | `Signup`, `Mypage`, `EmailSendControl`, `PremiumForm` |

프리미엄 화면의 결제 진행은 프로그램 내부의 UI·계정 상태 처리입니다. 외부 결제대행사와 연결된 실제 결제 기능은 포함하지 않습니다.

## 개인 기록에서 팀 협업까지

1. 로그인 후 탭을 통해 개인 달력·플래너·다이어리·시간표를 전환합니다.
2. 날짜나 시간대를 선택해 일정을 작성하고, 카테고리와 색상으로 구분합니다.
3. 팀 일정이 필요하면 공유 캘린더를 만들거나 초대 정보로 참여합니다.
4. 공유 캘린더의 구성원·일정 정보를 MySQL에 저장하고, 해당 캘린더의 채팅방에서 대화합니다.

채팅 서버는 클라이언트의 공유 캘린더 참여 정보를 받아 방을 구분합니다. 서버가 메시지를 전달하고 대화 기록은 `shared_calendar_chat` 테이블에 저장합니다. 클라이언트의 화면 상태와 서버 연결을 분리해 관리하는 구조입니다.

## 코드와 데이터 구조

```text
MobleCalendar.sln
calendar/
  MobleCalendar.csproj
  MainForm.cs                 탭과 화면 전환
  CalendarControl.cs          달력과 일정 표시
  Models/                     일정·탭·카테고리 자료형
  Services/                   일정 조회·저장과 화면 보조 서비스
  Repositories/               카테고리·색상 저장
  Rendering/                  달력 셀 렌더링
  CreateForm/                 일정·카테고리·공유 관리 폼
ChatServer/                   TCP 채팅 서버
Configuration/                클라이언트·서버의 공통 설정 로더
schema.sql                    MySQL 테이블 생성 스크립트
local.settings.example.json   접속정보 입력 예시
```

개인 기록은 `user_calendar`, `user_planner`, `user_diary`, `user_timetable`, `user_dday` 등에 나누어 저장합니다. 공유 기능은 `shared_calendar`, 구성원·일정·채팅 관련 테이블로 분리되어 있습니다. 화면 모델과 DB 접근 코드를 구분해 기능별 저장 흐름을 찾을 수 있도록 구성했습니다.

## 개발 환경

- C# / .NET 6 / Windows Forms
- MySQL, `MySql.Data`, `MySqlConnector`
- TCP 소켓과 비동기 메시지 처리
- `System.Net.Mail`을 이용한 초대 메일 발송

이 저장소는 기존 프로젝트의 .NET 6 대상 프레임워크를 유지합니다.

## 로컬에서 실행하기

Visual Studio에서 Windows 데스크톱 개발 환경을 준비하고 `MobleCalendar.sln`을 엽니다.

1. 새 DB가 필요하면 `schema.sql`로 구조를 준비합니다.
2. `local.settings.example.json`을 `local.settings.json`으로 복사해 DB와 메일 설정을 입력합니다.
3. 솔루션을 빌드하고 캘린더 프로그램을 실행합니다.
4. 채팅 기능을 사용할 때는 `ChatServer`도 실행합니다. 기본 TCP 포트는 `5000`이며, 클라이언트의 접속 주소는 `calendar/ChatForm.cs`에서 확인합니다.

```powershell
dotnet build MobleCalendar.sln -c Release
dotnet run --project ChatServer/ChatServer.csproj
```

GUI와 채팅 서버는 같은 공통 설정 로더를 사용합니다. `local.settings.json`은 빌드 시 실행 폴더로 복사되고 Git에서는 제외됩니다. 환경변수와 자세한 설정 방법은 [실행 설정 안내](docs/SETUP.md)에 정리했습니다.

## 구현에서 다룬 점

- **여러 화면의 상태 연결:** 탭 자료형과 공통 사용자 정보를 이용해 개인·공유 화면을 전환합니다.
- **일정 데이터의 구분:** 개인 일정과 공유 일정의 저장·조회 및 구성원 권한 처리를 분리합니다.
- **기록의 지속성:** 프로그램 종료 후에도 일정을 다시 조회할 수 있도록 MySQL과 연결합니다.
- **화면과 통신의 연결:** 공유 캘린더 ID를 채팅방과 연결하고 수신 메시지를 화면에 반영합니다.

## 확인한 범위와 남은 작업

Windows 환경에서 GUI와 ChatServer 빌드, 설정 로딩, 변경된 폼의 리소스 연결을 확인했습니다. 실제 MySQL 서버와 메일 계정을 사용한 전체 업무 흐름은 별도 환경 확인이 필요합니다.

외부 환경에 배포하려면 채팅 서버 주소 설정, 회원 인증·암호 관리, 통신 보안을 보완해야 합니다. 실제 결제 연동과 다중 사용자 운영 환경 검증은 현재 범위에 포함하지 않습니다.
