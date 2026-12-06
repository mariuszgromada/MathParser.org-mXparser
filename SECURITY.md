# Security Policy

## Security and Quality Commitment

Security, reliability, correctness, and robustness are fundamental priorities of the MathParser.org-mXparser project.

mXparser is continuously developed and maintained with a strong commitment to software quality, defensive programming, proactive security hardening, and responsible vulnerability management.

The project's approach to security and quality includes:

- Extensive automated unit and regression test suites.
- Comprehensive testing of mathematical correctness, expression parsing, numerical algorithms, and evaluation behavior.
- Testing of edge cases, boundary conditions, invalid inputs, and exceptional execution scenarios.
- Cross-language and cross-platform consistency testing.
- Continuous expansion of regression test coverage, including tests addressing reported security vulnerabilities.
- Proactive identification and elimination of potential security weaknesses.
- Configurable resource limits, execution safeguards, and defensive mechanisms.
- Continuous improvements to performance, stability, reliability, and security.
- Automated static security analysis using GitHub CodeQL.
- Continuous dependency vulnerability monitoring using GitHub Dependabot.
- Automated secret scanning to detect accidental exposure of sensitive credentials.

mXparser provides a comprehensive set of security-related features and configuration options, enabling developers to control computational complexity, resource consumption, recursion, expression processing, and execution behavior according to their application-specific requirements.

Where appropriate, security improvements aim not only to resolve individual vulnerabilities but also to address their underlying causes and mitigate entire classes of related security risks.

Security is considered an ongoing engineering responsibility and an integral part of the project's development lifecycle.

## Supported Versions

Security fixes are primarily provided in the latest stable release of mXparser. Users are strongly encouraged to keep their dependencies up to date.

Older versions may receive security fixes on a case-by-case basis. Backporting security fixes to previous releases is not guaranteed.

The latest releases are available at:

- [GitHub Releases](https://github.com/mariuszgromada/MathParser.org-mXparser/releases)
- [MathParser.org](https://mathparser.org/)

## Reporting a Vulnerability

If you discover a potential security vulnerability in mXparser, please report it privately using GitHub's Private Vulnerability Reporting:

**[Report a vulnerability](https://github.com/mariuszgromada/MathParser.org-mXparser/security/advisories/new)**

Please do not disclose unresolved vulnerabilities through public GitHub issues, pull requests, discussions, or other public channels.

To facilitate investigation and remediation, please include, where applicable:

- A description of the vulnerability and its potential security impact.
- Affected versions, implementations, and runtime environments.
- Steps to reproduce the issue.
- A minimal proof of concept.
- Expected and observed behavior.
- Suggested mitigations or fixes, if available.
- References to relevant CWE classifications or CVSS assessments, if available.

Please avoid including sensitive personal information, credentials, or confidential production data.

## Security Scope

mXparser is a general-purpose mathematical expression parsing and evaluation library available for multiple programming languages and runtime environments.

Security reports may include, but are not limited to:

- Denial of Service (DoS).
- Uncontrolled resource consumption.
- Algorithmic complexity vulnerabilities.
- Uncontrolled recursion and stack exhaustion.
- Excessive memory allocation or CPU consumption.
- Input validation and parsing vulnerabilities.
- Unsafe serialization or deserialization.
- Memory safety vulnerabilities.
- Security issues affecting language interoperability and runtime boundaries.

The security impact of a reported issue is evaluated in the context of the library's intended functionality, supported environments, and realistic usage scenarios.

## Built-in Security Features and Configurable Safeguards

mXparser provides a broad range of configurable mechanisms designed to improve the safety, predictability, and reliability of expression parsing and evaluation.

Depending on the library version and implementation, these mechanisms include:

- Evaluation depth limits.
- Evaluation work budgets.
- Recursion limits.
- Syntax nesting depth limits.
- Syntax dependency depth limits.
- Definition traversal depth limits.
- Sample array size limits.
- Automatic memoization capacity limits.
- Diagnostic output length limits.
- Syntax processing buffer limits.
- Calculation cancellation mechanisms.
- Controls for serialization and deserialization.
- Additional configuration options governing expression parsing, numerical computation, and execution behavior.

These mechanisms allow developers to establish appropriate computational boundaries while preserving the flexibility and expressive power of the library.

Security-related safeguards are continuously reviewed, extended, and strengthened as part of the project's ongoing development.

## Processing Untrusted Expressions

Mathematical expressions may inherently require substantial computational resources, depending on their complexity, recursion depth, numerical algorithms, and evaluation parameters.

Although mXparser provides extensive configurable resource limits and safeguards, applications processing untrusted input should adopt a defense-in-depth approach, including, where appropriate:

- Input validation and expression size limits.
- Appropriate configuration of mXparser resource limits.
- Execution time and memory limits.
- Execution cancellation.
- Process or runtime isolation.
- Application-level resource management and rate limiting.

The library's built-in safeguards should not be considered a substitute for application-level security controls or a complete security sandbox.

Developers are encouraged to configure the available safeguards according to their specific threat model, deployment environment, and operational requirements.

## Vulnerability Handling and Coordinated Disclosure

Reported vulnerabilities are handled through a coordinated disclosure process, which may include:

1. Initial assessment and validation.
2. Investigation of affected versions, implementations, and runtime environments.
3. Security impact and severity assessment.
4. Root cause analysis.
5. Development and validation of security fixes.
6. Broader security hardening, where appropriate.
7. Extension of automated security and regression test coverage.
8. Publication of patched releases.
9. Publication of a GitHub Security Advisory.
10. CVE assignment, where appropriate.

The project aims to make security fixes available before or alongside public disclosure whenever reasonably possible.

The time required to investigate and resolve a vulnerability depends on its severity, complexity, scope, and the availability of project resources.

Reporters are encouraged to coordinate disclosure with the project maintainer to minimize risks to affected users.

## Security Advisories

Published security advisories, including information about affected versions, patched releases, severity, and available mitigations, can be found at:

**[mXparser Security Advisories](https://github.com/mariuszgromada/MathParser.org-mXparser/security/advisories)**

Users are encouraged to monitor published advisories and upgrade to patched versions.

The publication of security advisories reflects the project's commitment to transparency, responsible vulnerability management, and continuous security improvement.

## Acknowledgments

The MathParser.org-mXparser project appreciates the contributions of security researchers, developers, and users who help identify and resolve security vulnerabilities.

Responsible vulnerability reporting is recognized as a valuable contribution to the project's security, quality, and long-term reliability.

Contributors may receive appropriate acknowledgment in published security advisories, subject to their consent.

Thank you for helping improve the security, reliability, and robustness of mXparser.
