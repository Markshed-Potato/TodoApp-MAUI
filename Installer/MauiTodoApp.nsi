; NSIS installer script for My Tasks (MauiTodoApp)
; Build via Installer\build-installer.ps1 (publishes first, then runs makensis).

Unicode true
Name "My Tasks"
RequestExecutionLevel user
SetCompressor /SOLID lzma
ShowInstDetails show
ShowUninstDetails show

!ifndef PUBLISH_DIR
  !define PUBLISH_DIR "..\artifacts\publish\win-x64"
!endif
!ifndef OUTFILE
  !define OUTFILE "MauiTodoApp-Setup.exe"
!endif

!define APP_NAME "My Tasks"
!define APP_EXE "MauiTodoApp.exe"
!define APP_PUBLISHER "Markshed-Potato"
!define APP_VERSION "1.0.0"
!define UNINSTALL_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\MauiTodoApp"

OutFile "${OUTFILE}"
InstallDir "$LOCALAPPDATA\Programs\My Tasks"
InstallDirRegKey HKCU "Software\MauiTodoApp" "InstallDir"

!include "MUI2.nsh"
!include "FileFunc.nsh"

!define MUI_ICON "${PUBLISH_DIR}\todo.ico"
!define MUI_UNICON "${PUBLISH_DIR}\todo.ico"
!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN "$INSTDIR\${APP_EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "Launch ${APP_NAME}"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

Section "My Tasks" SecMain
  SectionIn RO

  SetOutPath "$INSTDIR"
  File /r "${PUBLISH_DIR}\*.*"

  WriteUninstaller "$INSTDIR\Uninstall.exe"

  WriteRegStr HKCU "Software\MauiTodoApp" "InstallDir" "$INSTDIR"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "DisplayName" "${APP_NAME}"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "DisplayVersion" "${APP_VERSION}"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "Publisher" "${APP_PUBLISHER}"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "DisplayIcon" "$INSTDIR\todo.ico"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINSTALL_KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "${UNINSTALL_KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKCU "${UNINSTALL_KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINSTALL_KEY}" "NoRepair" 1

  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  WriteRegDWORD HKCU "${UNINSTALL_KEY}" "EstimatedSize" "$0"

  SetShellVarContext current
  CreateDirectory "$SMPROGRAMS\My Tasks"
  CreateShortcut "$SMPROGRAMS\My Tasks\My Tasks.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\todo.ico" 0
  CreateShortcut "$SMPROGRAMS\My Tasks\Uninstall My Tasks.lnk" "$INSTDIR\Uninstall.exe"
  CreateShortcut "$DESKTOP\My Tasks.lnk" "$INSTDIR\${APP_EXE}" "" "$INSTDIR\todo.ico" 0
SectionEnd

Section "Uninstall"
  SetShellVarContext current

  Delete "$DESKTOP\My Tasks.lnk"
  Delete "$SMPROGRAMS\My Tasks\My Tasks.lnk"
  Delete "$SMPROGRAMS\My Tasks\Uninstall My Tasks.lnk"
  RMDir "$SMPROGRAMS\My Tasks"

  DeleteRegKey HKCU "${UNINSTALL_KEY}"
  DeleteRegKey HKCU "Software\MauiTodoApp"

  RMDir /r "$INSTDIR"
SectionEnd
