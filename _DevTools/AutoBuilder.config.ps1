
#solution name to build
$solutionName = "ABUtils"

#set version
$versionMajor = "1"
$versionMinor = "0"
$versionBuild = GetVersionBuild
$versionRevision = "49"
#build version number
$assemblyVersion = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision
$fileVersion = $assemblyVersion

#base folder for of the solution
$baseDir  = Resolve-Path .\..\

#release folder for of the solution
$releaseDir = Resolve-Path .\..\..\Release

#builder parameters
$buildDebugAndRelease = $false
$treatWarningsAsErrors = $true
$releaseDebugFiles = $false

#remove elder release builds for the actual version
$removeElderReleaseWithSameVersion = $true

#folders and files to exclude from the packaged release Source
$releaseSrcExcludeFolders = @('"_DevTools"', '".git"');
$releaseSrcExcludeFiles = @('".git*"');

#builds array
#include here all the solutions file to build	
$builds = @(
	@{
		#solutions filename (.sln)
		Name = "ABUtils";
		#msbuild optionals contants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABUtilsArchiver.Test";
			},
			@{
				Name = "ABUtilsArchiver.TestConsole";
			},
			@{
				Name = "ABUtilsConfiguration.Test";
			},
			@{
				Name = "ABUtilsConfiguration.TestConsole";
			},
			@{
				Name = "ABUtilsCrypto.Test";
			},
			@{
				Name = "ABUtilsCrypto.TestConsole";
			}
			@{
				Name = "ABUtilsData.Test";
			},
			@{
				Name = "ABUtilsData.TestConsole";
			}
			@{
				Name = "ABUtilsEntityFramework.Test";
			},
			@{
				Name = "ABUtilsEntityFramework.TestConsole";
			},
			@{
				Name = "ABUtilsInstaller.Test";
			},
			@{
				Name = "ABUtilsInstaller.TestConsole";
			},
			@{
				Name = "ABUtilsLDAP.Test";
			},
			@{
				Name = "ABUtilsLDAP.TestConsole";
			},
			@{
				Name = "ABUtilsMiniReport.Test";
			},
			@{
				Name = "ABUtilsMiniReport.TestConsole";
			},
			@{
				Name = "ABUtilsUI.Test";
			},
			@{
				Name = "ABUtilsUI.TestConsole";
			}
			
		);
		#files to include in the release binary package
		ReleaseBinIncludeFiles = @();
		#unit tests to run
		Tests = @(
			@{
				Name = "ABUtilsArchiver.Test";
				TestDll = "ABUtilsArchiver.Test.dll"
			},
			@{
				Name = "ABUtilsConfiguration.Test";
				TestDll = "ABUtilsConfiguration.Test.dll"
			},
			@{
				Name = "ABUtilsCrypto.Test";
				TestDll = "ABUtilsCrypto.Test.dll"
			},
			@{
				Name = "ABUtilsData.Test";
				TestDll = "ABUtilsData.Test.dll"
			},
			@{
				Name = "ABUtilsEntityFramework.Test";
				TestDll = "ABUtilsEntityFramework.Test.dll"
			},
			@{
				Name = "ABUtilsInstaller.Test";
				TestDll = "ABUtilsInstaller.Test.dll"
			},
			@{
				Name = "ABUtilsMiniReport.Test";
				TestDll = "ABUtilsMiniReport.Test.dll"
			},
			@{
				Name = "ABUtilsUI.Test";
				TestDll = "ABUtilsUI.Test.dll"
			}
		);
		#commands to run before packaging of the release source
		ReleaseSrcCmd = @(
			@{
				Cmd = ".\dbsql-backuptsql.bat Src"
			},
			@{
				Cmd = ".\dbsql-backupsqlschema.bat Src"
			}
		);
		#commands to run before packaging of the release source
		ReleaseBinCmd = @(
			@{
				Cmd = ".\copylicense.bat"
			}
		);
	};
)