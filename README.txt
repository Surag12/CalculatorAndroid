C# ANDROID CALCULATOR - BUILD USING GITHUB ACTIONS

This project creates a simple Android calculator with:
- Number 1 and Number 2 input boxes
- +, -, ×, ÷ buttons
- Answer field
- Clear button

BUILD USING ONLY YOUR PHONE:
1. Download and extract this ZIP on your phone.
2. Open https://github.com and sign in.
3. Create a NEW repository. Name it CalculatorAndroid.
4. On the repository page, choose Add file > Upload files.
5. Upload the CONTENTS of this extracted project (including the .github folder).
   Important: .github/workflows/build-android.yml must be in that exact folder path.
6. Commit the uploaded files to the main branch.
7. Open the repository's Actions tab.
8. Select "Build Android Calculator APK".
9. Tap "Run workflow" if it has not started automatically.
10. Wait for the run to finish successfully.
11. Open the completed workflow run and download the artifact named
    Calculator-Android-APK. GitHub downloads it as a ZIP containing the APK.

NOTES:
- This is a .NET MAUI Android app, not a Windows Forms app.
- The C# Shell app cannot build this project.
- GitHub Actions builds it on a hosted Windows machine, so your own PC is not needed.
- Do not upload passwords, tokens, or signing keys to the repository.
update 
