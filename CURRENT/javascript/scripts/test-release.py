#/*
# @(#)test-release.py        6.2.0    2026-12-05
#
# MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
# The most up-to-date license is available at the below link:
# - https://mathparser.org/mxparser-license
#
# AUTHOR: Copyright 2010 - 2026 Mariusz Gromada - All rights reserved
# PUBLISHER: INFIMA - https://payhip.com/infima
#
# SOFTWARE means source code and/or binary form and/or documentation.
# PRODUCT: MathParser.org-mXparser SOFTWARE
# LICENSE: DUAL LICENSE AGREEMENT
#
# BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
# BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.
#
# The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
# model designed to meet the needs of both non-commercial use and commercial
# use.
#
# NON-COMMERCIAL USE means any use or activity where a fee is not charged
# and the purpose is not the sale of a good or service, and the use or
# activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
# include:
#
# 1. Non-commercial open-source software.
# 2. Non-commercial mobile applications.
# 3. Non-commercial desktop software.
# 4. Non-commercial web applications/solutions.
# 5. Non-commercial use in research, scholarly and educational context.
#
# The above list is non-exhaustive and illustrative only.
#
# COMMERCIAL USE means any use or activity where a fee is charged or the
# purpose is the sale of a good or service, or the use or activity is
# intended to produce a profit. COMMERCIAL USE examples:
#
# 1. OEMs (Original Equipment Manufacturers).
# 2. ISVs (Independent Software Vendors).
# 3. VARs (Value Added Resellers).
# 4. Other distributors that combine and distribute commercially licensed
#    software.
#
# The above list is non-exhaustive and illustrative only.
#
# IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
# APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:
#
# 1. https://mathparser.org/order-commercial-license
# 2. https://payhip.com/infima
#
# NON-COMMERCIAL LICENSE
#
# Redistribution and use of the PRODUCT in source and/or binary forms,
# with or without modification, are permitted provided that the following
# conditions are met:
#
# 1. Redistributions of source code must retain the unmodified content of
#    the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
#    the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
#    the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
#    and the following DISCLAIMER.
# 2. Redistributions in binary form must reproduce the entire content of
#    MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
#    and/or other materials provided with the distribution, including the
#    definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
#    NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
#    and the following DISCLAIMER.
# 3. Any form of redistribution requires confirmation and signature of
#    the NON-COMMERCIAL USE by successfully calling the method:
#       License.iConfirmNonCommercialUse(...)
#    The method call is used only internally for logging purposes, and
#    there is no connection with other external services, and no data is
#    sent or collected. The lack of a method call (or its successful call)
#    does not affect the operation of the PRODUCT in any way. Please see
#    the API documentation.
#
# COMMERCIAL LICENSE
#
#  1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
#     you to download, install, and use up to three copies of the PRODUCT to
#     perform integration tests, confirm the quality of the PRODUCT, and
#     its suitability. The testing period should be limited to fourteen
#     days. Tests should be performed under the test environments conditions
#     and not for profit generation.
#  2. Provided that you purchased a license from "INFIMA" online store
#     (store address: https://mathparser.org/order-commercial-license or
#     https://payhip.com/infima), and you comply with all terms and
#     conditions below, and you have acknowledged and understood the
#     following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
#     license with the following rights:
#  3. The license is granted only to you, the person or entity that made
#     the purchase, identified and confirmed by the data provided during
#     the purchase.
#  4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
#     license is granted only for the PRODUCT version specified in the
#     purchase. The upgrade policy gives you additional rights, described
#     in the dedicated section below.
#  5. If you purchased a license in the "SUBSCRIPTION" model, you may
#     install and use any version of the PRODUCT during the subscription
#     validity period.
#  6. If you purchased a "SINGLE LICENSE" you may install and use the
#     PRODUCT on/from one workstation that is located/accessible at/from
#     any of your premises.
#  7. Additional copies of the PRODUCT may be installed and used on/from
#     more than one workstation, limited to the number of workstations
#     purchased per order.
#  8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
#     and used on/from all workstations located/accessible at/from any
#     of your premises.
#  9. You may incorporate the unmodified PRODUCT into your own products
#     and software.
# 10. If you purchased a license with the "SOURCE CODE" option, you may
#     modify the PRODUCT's source code and incorporate the modified source
#     code into your own products and/or software.
# 11. Provided that the license validity period has not expired, you may
#     distribute your product and/or software with the incorporated
#     PRODUCT royalty-free.
# 12. You may make copies of the PRODUCT for backup and archival purposes.
# 13. Any form of redistribution requires confirmation and signature of
#     the COMMERCIAL USE by successfully calling the method:
#        License.iConfirmCommercialUse(...)
#     The method call is used only internally for logging purposes, and
#     there is no connection with other external services, and no data is
#     sent or collected. The lack of a method call (or its successful call)
#     does not affect the operation of the PRODUCT in any way. Please see
#     the API documentation.
# 14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
#     you in this agreement.
#
# ADDITIONAL CLARIFICATION ON WORKSTATION
#
# A workstation is a device, a remote device, or a virtual device, used by
# you, your employees, or other entities to whom you have commissioned
# tasks. For example, the number of workstations may refer to the number
# of software developers, engineers, architects, scientists, and other
# professionals who use the PRODUCT on your behalf. The number of
# workstations is not the number of copies of your end-product that you
# distribute to your end-users.
#
# By purchasing the COMMERCIAL LICENSE, you only pay for the number of
# workstations, while the number of copies/users of your final product
# (delivered to your end-users) is not limited.
#
# Below are some examples to help you select the right license size:
#
# Example 1: Single Workstation License
# Only one developer works on the development of your application. You do
# not use separate environments for testing, meaning you design, create,
# test, and compile your final application on one environment. In this
# case, you need a license for a single workstation.
#
# Example 2: Up to 5 Workstations License
# Two developers are working on the development of your application.
# Additionally, one tester conducts tests in a separate environment.
# You use three workstations in total, so you need a license for up to
# five workstations.
#
# Example 3: Up to 20 Workstations License
# Ten developers are working on the development of your application.
# Additionally, five testers conduct tests in separate environments.
# You use fifteen workstations in total, so you need a license for
# up to twenty workstations.
#
# Example 4: Site License
# Several dozen developers and testers work on the development of your
# application using multiple environments. You have a large,
# multi-disciplinary team involved in creating your solution. As your team
# is growing and you want to avoid licensing limitations, the best choice
# would be a site license.
#
# UPGRADE POLICY
#
# The PRODUCT is versioned according to the following convention:
#
#    [MAJOR].[MINOR].[PATCH]
#
# 1. COMMERCIAL LICENSE holders can install and use the updated version
#    for bug fixes free of charge, i.e. if you have purchased a license
#    for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
#    all releases specified in the [PATCH] version (e.g., 5.0.2).
#    The license terms remain unchanged after the update.
# 2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
#    can install and use the updated version [MAJOR].[MINOR + 1] free of
#    charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
#    license terms remain unchanged after the update.
# 3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
#    not eligible for the free upgrade, can claim a discount when
#    purchasing the upgrade. For this purpose, please contact us via e-mail.
#
# DISCLAIMER
#
# THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
# OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
# WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
# DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
# LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
# CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
# SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
# INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
# CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
# ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
# THE POSSIBILITY OF SUCH DAMAGE.
#
# THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
# THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
# OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.
#
# CONTACT
#
# - e-mail: info@mathparser.org
# - website: https://mathparser.org
# - source code: https://github.com/mariuszgromada/MathParser.org-mXparser
# - online store: https://mathparser.org/order-commercial-license
# - online store: https://payhip.com/infima
#*/

"""Run the public JavaScript regression suite against a local npm release archive."""

import argparse
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import uuid


PROJECT = Path(__file__).resolve().parents[1]
REGRESSION = Path('test/regression')
REGRESSION_INPUTS = (
    REGRESSION.as_posix(),
    'test/behavior.mjs',
    'test/callback-recovery.mjs',
    'test/cancellation-behavior.mjs',
    'test/cancellation-pool.mjs',
    'test/clone-contract.mjs',
    'test/latex-behavior.mjs',
    'test/latex-reference.json',
    'test/mathjson-behavior.mjs',
    'test/nancoal-atan2-behavior.mjs',
)


def copy_regression_inputs(consumer):
    tracked = subprocess.check_output(
        ['git', 'ls-files', '-z', '--', *REGRESSION_INPUTS], cwd=PROJECT)
    files = [Path(path) for path in tracked.decode('utf-8').split('\0') if path]
    required = {REGRESSION / 'run.mjs', *(Path(path) for path in REGRESSION_INPUTS[1:])}
    missing = required.difference(files)
    if missing:
        raise RuntimeError(f'Regression inputs are missing from Git: {", ".join(sorted(p.as_posix() for p in missing))}')
    for path in files:
        target = consumer / path
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(PROJECT / path, target)


def failed_test_ids(path):
    report = json.loads(path.read_text(encoding='utf-8'))
    tests = report.get('tests') if isinstance(report, dict) else None
    if not isinstance(tests, list) or any(not isinstance(test, dict) for test in tests):
        raise ValueError(f'Expected a JS/WASM regression report with test results: {path}')
    ids = [test.get('cpp_id') for test in tests if test.get('status') == 'FAIL']
    if not ids:
        raise ValueError(f'No failed JS/WASM tests in {path}')
    if any(not isinstance(test_id, str) or not test_id for test_id in ids):
        raise ValueError(f'A failed test is missing its C++ ID in {path}')
    return ids


def run():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--archive', type=Path,
                        help='Archive to test (default: build/packages/<name>-<version>.tgz)')
    parser.add_argument('--quiet', action='store_true',
                        help='Show periodic progress instead of individual passing cases')
    selection = parser.add_mutually_exclusive_group()
    selection.add_argument('--test-id', metavar='ID', nargs='+', action='extend',
                           help='Run only the listed C++ case IDs')
    selection.add_argument('--rerun-failed', metavar='REPORT', type=Path,
                           help='Run only the failed cases from this regression.json')
    args = parser.parse_args()

    selected = args.test_id or (failed_test_ids(args.rerun_failed) if args.rerun_failed else [])
    selected = list(dict.fromkeys(selected))

    manifest = json.loads((PROJECT / 'package.json').read_text(encoding='utf-8'))
    name, version = manifest['name'], manifest['version']
    filename = f"{name.removeprefix('@').replace('/', '-')}-{version}.tgz"
    archive = (args.archive or PROJECT / 'build' / 'packages' / filename).resolve()
    if not archive.is_file():
        raise FileNotFoundError(f'Archive not found: {archive}. Run npm run pack:release first.')

    node = shutil.which('node')
    npm = shutil.which('npm.cmd' if os.name == 'nt' else 'npm')
    if not node or not npm:
        raise RuntimeError('Node.js and npm must be available on PATH')

    runner = REGRESSION / 'run.mjs'
    consumer = PROJECT / 'build' / 'release-tests' / f'run-{uuid.uuid4().hex}'
    consumer.mkdir(parents=True)
    copy_regression_inputs(consumer)

    (consumer / 'package.json').write_text('{"private":true}\n', encoding='utf-8')
    local_archive = consumer / 'release.tgz'
    shutil.copyfile(archive, local_archive)
    checksum = hashlib.sha256(local_archive.read_bytes()).hexdigest()
    (consumer / 'archive-sha256.txt').write_text(checksum + '\n', encoding='ascii')
    report = consumer / 'regression.json'
    print(f'Testing {name}@{version} from {archive}', flush=True)
    print(f'Archive SHA-256: {checksum}', flush=True)
    print(f'Regression report: {report}', flush=True)

    subprocess.run(
        [npm, 'install', '--offline', '--ignore-scripts', '--no-audit', '--no-fund',
         '--no-package-lock', '--no-update-notifier', '--cache', '.npm-cache', './release.tgz'],
        cwd=consumer, check=True)

    installed = consumer / 'node_modules' / name / 'package.json'
    package = json.loads(installed.read_text(encoding='utf-8'))
    if (package['name'], package['version']) != (name, version):
        raise RuntimeError(f"Expected {name}@{version}, got {package['name']}@{package['version']}")

    env = os.environ.copy()
    # Resolve the package from the consumer directory even with a development override set.
    env.pop('MXPARSER_MODULE', None)
    env.pop('MXPARSER_TEST_LOADER', None)
    env['MXPARSER_TEST_REPORT'] = str(report)
    command = [node, str(runner)]
    if not args.quiet:
        command.append('--verbose')
    if selected:
        command.append('--partial')
        command.extend(f'--test-id={test_id}' for test_id in selected)
    subprocess.run(command, cwd=consumer, env=env, check=True)

    result = json.loads(report.read_text(encoding='utf-8'))
    expected_status = 'PARTIAL' if selected and result['not_selected'] else 'PASS'
    if (result['status'] != expected_status or result['unmapped']
            or not 0 < result['executed'] == result['passed']):
        raise RuntimeError(f'The regression report does not record a complete pass: {report}')
    if selected and (result['selection'] != selected or result['executed'] != len(selected)):
        raise RuntimeError(f'The regression report does not cover the requested case IDs: {report}')


if __name__ == '__main__':
    try:
        run()
    except subprocess.CalledProcessError as error:
        print(f'Release regression command exited with code {error.returncode}', file=sys.stderr)
        sys.exit(error.returncode)
    except (OSError, RuntimeError, ValueError, KeyError) as error:
        raise SystemExit(f'Release regression failed: {error}')
