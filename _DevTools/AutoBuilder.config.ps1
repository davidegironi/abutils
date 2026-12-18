
#solution name to build
$solutionName = "ABUtils"

#set version
$versionMajor = "1"
$versionMinor = "1"
$versionBuild = GetVersionBuild
$versionRevision = "1"
#build version number
$version = GetVersion $versionMajor $versionMinor $versionBuild $versionRevision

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
		#msbuild optionals constants
		Constants = "";
		#projects to exclude from the release binary package
		ReleaseBinExcludeProjects = @(
			@{
				Name = "ABUtilsArchiver.Test";
			},
			@{
				Name = "ABUtilsConfiguration.Test";
			},
			@{
				Name = "ABUtilsCrypto.Test";
			},
			@{
				Name = "ABUtilsData.Test";
			},
			@{
				Name = "ABUtilsEntityFramework.Test";
			},
			@{
				Name = "ABUtilsInstaller.Test";
			},
			@{
				Name = "ABUtilsLDAP.Test";
			},
			@{
				Name = "ABUtilsMiniReport.Test";
			},
			@{
				Name = "ABUtilsUI.Test";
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
				Cmd = ".\packagesupdate-aviobrain.bat"
			},
			@{
				Cmd = ".\license-generatethirdparty.bat"
			},
			@{
				Cmd = ".\copylicense.bat"
			}
		);
	};
)