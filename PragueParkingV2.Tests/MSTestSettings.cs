//Changed the workers to 1 to disable parallel test execution at the method level. Tests were flaky due to sharing the same data file (vehicles.json).
[assembly: Parallelize(Workers = 1, Scope = ExecutionScope.ClassLevel)]

