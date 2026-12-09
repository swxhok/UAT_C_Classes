// Cap parallel workers to 2 so this POC stays safely within the org's 5-thread BrowserStack Automate pool.
[assembly: Parallelize(Workers = 2, Scope = ExecutionScope.MethodLevel)]

