/*
 * @(#)SerializationUtils.cs        6.2.0    2026-12-02
 *
 * MathParser.org-mXparser DUAL LICENSE AGREEMENT as of date 2024-05-19
 * The most up-to-date license is available at the below link:
 * - https://mathparser.org/mxparser-license
 *
 * AUTHOR: Copyright 2010 - 2024 Mariusz Gromada - All rights reserved
 * PUBLISHER: INFIMA - https://payhip.com/infima
 *
 * SOFTWARE means source code and/or binary form and/or documentation.
 * PRODUCT: MathParser.org-mXparser SOFTWARE
 * LICENSE: DUAL LICENSE AGREEMENT
 *
 * BY INSTALLING, COPYING, OR OTHERWISE USING THE PRODUCT, YOU AGREE TO BE
 * BOUND BY ALL OF THE TERMS AND CONDITIONS OF THE DUAL LICENSE AGREEMENT.
 *
 * The AUTHOR & PUBLISHER provide the PRODUCT under the DUAL LICENSE AGREEMENT
 * model designed to meet the needs of both non-commercial use and commercial
 * use.
 *
 * NON-COMMERCIAL USE means any use or activity where a fee is not charged
 * and the purpose is not the sale of a good or service, and the use or
 * activity is not intended to produce a profit. Examples of NON-COMMERCIAL USE
 * include:
 *
 * 1. Non-commercial open-source software.
 * 2. Non-commercial mobile applications.
 * 3. Non-commercial desktop software.
 * 4. Non-commercial web applications/solutions.
 * 5. Non-commercial use in research, scholarly and educational context.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * COMMERCIAL USE means any use or activity where a fee is charged or the
 * purpose is the sale of a good or service, or the use or activity is
 * intended to produce a profit. COMMERCIAL USE examples:
 *
 * 1. OEMs (Original Equipment Manufacturers).
 * 2. ISVs (Independent Software Vendors).
 * 3. VARs (Value Added Resellers).
 * 4. Other distributors that combine and distribute commercially licensed
 *    software.
 *
 * The above list is non-exhaustive and illustrative only.
 *
 * IN CASE YOU WANT TO USE THE PRODUCT COMMERCIALLY, YOU MUST PURCHASE THE
 * APPROPRIATE LICENSE FROM "INFIMA" ONLINE STORE, STORE ADDRESS:
 *
 * 1. https://mathparser.org/order-commercial-license
 * 2. https://payhip.com/infima
 *
 * NON-COMMERCIAL LICENSE
 *
 * Redistribution and use of the PRODUCT in source and/or binary forms,
 * with or without modification, are permitted provided that the following
 * conditions are met:
 *
 * 1. Redistributions of source code must retain the unmodified content of
 *    the entire MathParser.org-mXparser DUAL LICENSE AGREEMENT, including
 *    the definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE,
 *    the NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 2. Redistributions in binary form must reproduce the entire content of
 *    MathParser.org-mXparser DUAL LICENSE AGREEMENT in the documentation
 *    and/or other materials provided with the distribution, including the
 *    definition of NON-COMMERCIAL USE, the definition of COMMERCIAL USE, the
 *    NON-COMMERCIAL LICENSE conditions, the COMMERCIAL LICENSE conditions,
 *    and the following DISCLAIMER.
 * 3. Any form of redistribution requires confirmation and signature of
 *    the NON-COMMERCIAL USE by successfully calling the method:
 *       License.iConfirmNonCommercialUse(...)
 *    The method call is used only internally for logging purposes, and
 *    there is no connection with other external services, and no data is
 *    sent or collected. The lack of a method call (or its successful call)
 *    does not affect the operation of the PRODUCT in any way. Please see
 *    the API documentation.
 *
 * COMMERCIAL LICENSE
 *
 *  1. Before purchasing a commercial license, the AUTHOR & PUBLISHER allow
 *     you to download, install, and use up to three copies of the PRODUCT to
 *     perform integration tests, confirm the quality of the PRODUCT, and
 *     its suitability. The testing period should be limited to fourteen
 *     days. Tests should be performed under the test environments conditions
 *     and not for profit generation.
 *  2. Provided that you purchased a license from "INFIMA" online store
 *     (store address: https://mathparser.org/order-commercial-license or
 *     https://payhip.com/infima), and you comply with all terms and
 *     conditions below, and you have acknowledged and understood the
 *     following DISCLAIMER, the AUTHOR & PUBLISHER grant you a nonexclusive
 *     license with the following rights:
 *  3. The license is granted only to you, the person or entity that made
 *     the purchase, identified and confirmed by the data provided during
 *     the purchase.
 *  4. If you purchased a license in the "ONE-TIME PURCHASE" model, the
 *     license is granted only for the PRODUCT version specified in the
 *     purchase. The upgrade policy gives you additional rights, described
 *     in the dedicated section below.
 *  5. If you purchased a license in the "SUBSCRIPTION" model, you may
 *     install and use any version of the PRODUCT during the subscription
 *     validity period.
 *  6. If you purchased a "SINGLE LICENSE" you may install and use the
 *     PRODUCT on/from one workstation that is located/accessible at/from
 *     any of your premises.
 *  7. Additional copies of the PRODUCT may be installed and used on/from
 *     more than one workstation, limited to the number of workstations
 *     purchased per order.
 *  8. If you purchased a "SITE LICENSE", the PRODUCT may be installed
 *     and used on/from all workstations located/accessible at/from any
 *     of your premises.
 *  9. You may incorporate the unmodified PRODUCT into your own products
 *     and software.
 * 10. If you purchased a license with the "SOURCE CODE" option, you may
 *     modify the PRODUCT's source code and incorporate the modified source
 *     code into your own products and/or software.
 * 11. Provided that the license validity period has not expired, you may
 *     distribute your product and/or software with the incorporated
 *     PRODUCT royalty-free.
 * 12. You may make copies of the PRODUCT for backup and archival purposes.
 * 13. Any form of redistribution requires confirmation and signature of
 *     the COMMERCIAL USE by successfully calling the method:
 *        License.iConfirmCommercialUse(...)
 *     The method call is used only internally for logging purposes, and
 *     there is no connection with other external services, and no data is
 *     sent or collected. The lack of a method call (or its successful call)
 *     does not affect the operation of the PRODUCT in any way. Please see
 *     the API documentation.
 * 14. The AUTHOR & PUBLISHER reserve all rights not expressly granted to
 *     you in this agreement.
 *
 * ADDITIONAL CLARIFICATION ON WORKSTATION
 *
 * A workstation is a device, a remote device, or a virtual device, used by
 * you, your employees, or other entities to whom you have commissioned
 * tasks. For example, the number of workstations may refer to the number
 * of software developers, engineers, architects, scientists, and other
 * professionals who use the PRODUCT on your behalf. The number of
 * workstations is not the number of copies of your end-product that you
 * distribute to your end-users.
 *
 * By purchasing the COMMERCIAL LICENSE, you only pay for the number of
 * workstations, while the number of copies/users of your final product
 * (delivered to your end-users) is not limited.
 *
 * Below are some examples to help you select the right license size:
 *
 * Example 1: Single Workstation License
 * Only one developer works on the development of your application. You do
 * not use separate environments for testing, meaning you design, create,
 * test, and compile your final application on one environment. In this
 * case, you need a license for a single workstation.
 *
 * Example 2: Up to 5 Workstations License
 * Two developers are working on the development of your application.
 * Additionally, one tester conducts tests in a separate environment.
 * You use three workstations in total, so you need a license for up to
 * five workstations.
 *
 * Example 3: Up to 20 Workstations License
 * Ten developers are working on the development of your application.
 * Additionally, five testers conduct tests in separate environments.
 * You use fifteen workstations in total, so you need a license for
 * up to twenty workstations.
 *
 * Example 4: Site License
 * Several dozen developers and testers work on the development of your
 * application using multiple environments. You have a large,
 * multi-disciplinary team involved in creating your solution. As your team
 * is growing and you want to avoid licensing limitations, the best choice
 * would be a site license.
 *
 * UPGRADE POLICY
 *
 * The PRODUCT is versioned according to the following convention:
 *
 *    [MAJOR].[MINOR].[PATCH]
 *
 * 1. COMMERCIAL LICENSE holders can install and use the updated version
 *    for bug fixes free of charge, i.e. if you have purchased a license
 *    for the [MAJOR].[MINOR] version (e.g., 5.0), you can freely install
 *    all releases specified in the [PATCH] version (e.g., 5.0.2).
 *    The license terms remain unchanged after the update.
 * 2. COMMERCIAL LICENSE holders for the [MAJOR].[MINOR] version (e.g., 5.0)
 *    can install and use the updated version [MAJOR].[MINOR + 1] free of
 *    charge, i.e., plus one release in the [MINOR] range (e.g., 5.1). The
 *    license terms remain unchanged after the update.
 * 3. COMMERCIAL LICENSE holders who wish to upgrade their version, but are
 *    not eligible for the free upgrade, can claim a discount when
 *    purchasing the upgrade. For this purpose, please contact us via e-mail.
 *
 * DISCLAIMER
 *
 * THIS PRODUCT IS PROVIDED BY THE AUTHOR & PUBLISHER "AS IS" AND ANY EXPRESS
 * OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
 * WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
 * DISCLAIMED. IN NO EVENT SHALL AUTHOR OR PUBLISHER OR CONTRIBUTORS BE
 * LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
 * INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
 * CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
 * ARISING IN ANY WAY OUT OF THE USE OF THIS PRODUCT, EVEN IF ADVISED OF
 * THE POSSIBILITY OF SUCH DAMAGE.
 *
 * THE VIEWS AND CONCLUSIONS CONTAINED IN THE PRODUCT AND DOCUMENTATION ARE
 * THOSE OF THE AUTHORS AND SHOULD NOT BE INTERPRETED AS REPRESENTING
 * OFFICIAL POLICIES, EITHER EXPRESSED OR IMPLIED, OF THE AUTHOR OR PUBLISHER.
 *
 * CONTACT
 *
 * - e-mail: info@mathparser.org
 * - website: https://mathparser.org
 * - source code: https://github.com/mariuszgromada/MathParser.org-mXparser
 * - online store: https://mathparser.org/order-commercial-license
 * - online store: https://payhip.com/infima
 */
using System;
using System.IO;
using System.Runtime.Serialization;
#if NET7_0_OR_GREATER
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Xml;
using org.mariuszgromada.math.mxparser.parsertokens;
#else
using System.Runtime.Serialization.Formatters.Binary;
#endif

namespace org.mariuszgromada.math.mxparser {
    /// <summary>A utility class for simplified serialization and deserialization of parser objects (and not only).
    ///
    /// Important - using binary serialization you confirm that
    /// you understand the security risks.
    ///
    /// WARNING: Deserializing data from an untrusted source can introduce
    /// security vulnerabilities to your application. Depending on the settings
    /// used during deserialization, untrusted data may be able to execute
    /// arbitrary code or cause a denial of service attack. Untrusted data
    /// can come from over the network from an untrusted source
    /// (e.g. any network client), or it can be manipulated/tampered by
    /// an intermediary while in transit over an unauthenticated connection,
    /// or from local storage where it may have been compromised/tampered,
    /// or from many other sources. MathParser.org-mXparser does not provide
    /// any means to authenticate data or secure it from tampering.
    /// Use an appropriate data authentication method before deserializing.
    /// Be very mindful of these attack scenarios; many projects and companies
    /// and users of serialization libraries in general have been bitten by
    /// untrusted deserialization of user data in the past.</summary>
    /// <seealso cref="org.mariuszgromada.math.mxparser.Expression"/>
    /// <seealso cref="org.mariuszgromada.math.mxparser.Argument"/>
    /// <seealso cref="org.mariuszgromada.math.mxparser.RecursiveArgument"/>
    /// <seealso cref="org.mariuszgromada.math.mxparser.Constant"/>
    /// <seealso cref="org.mariuszgromada.math.mxparser.Function"/>
    /// <remarks><para>Author: <b>Mariusz Gromada</b><br/>
    ///                 <a href="https://mathparser.org">MathParser.org - mXparser project page</a><br/>
    ///                 <a href="https://github.com/mariuszgromada/MathParser.org-mXparser">mXparser on GitHub</a><br/>
    ///                 <a href="https://payhip.com/INFIMA">INFIMA place to purchase a commercial MathParser.org-mXparser software license</a><br/>
    ///                 <a href="mailto:info@mathparser.org">info@mathparser.org</a><br/>
    ///                 <a href="https://scalarmath.org/">ScalarMath.org - a powerful math engine and math scripting language</a><br/>
    ///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.lite">Scalar Lite</a><br/>
    ///                 <a href="https://play.google.com/store/apps/details?id=org.mathparser.scalar.pro">Scalar Pro</a><br/>
    ///                 <a href="https://mathspace.pl">MathSpace.pl</a><br/></para><para>Version: 6.2.0</para></remarks>
    [CLSCompliant(true)]
    public sealed class SerializationUtils {
        private static volatile bool binarySerializationEnabled = false;
        /// <summary>Enables binary serialization done by the SerializationUtils.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        public static void enableBinarySerializationIamAwareOfSecurityRisks() {
            binarySerializationEnabled = true;
            logLastOperationMessage(true, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_ENABLED);
        }
        /// <summary>Disables binary serialization done by the SerializationUtils.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        public static void disableBinarySerialization() {
            binarySerializationEnabled = false;
            logLastOperationMessage(true, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
        }
        /// <summary>Returns whether binary serialization done by SerializationUtils is enabled by.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <returns>True if enabled, false if disabled.</returns>
        public static bool isBinarySerializationEnabled() {
            return binarySerializationEnabled;
        }
        private sealed class OperationStatus {
            internal readonly bool successful;
            internal readonly String message;

            internal OperationStatus(bool successful, String message) {
                this.successful = successful;
                this.message = message;
            }
        }

        private static volatile OperationStatus lastOperation = new OperationStatus(false, StringInvariant.EMPTY);
        /// <summary>Information whether the last ordered operation under
        /// any serialization or deserialization method was correctly
        /// performed.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <returns>true if the operation was performed correctly, otherwise false.</returns>
        public static bool checkLastOperationWasSuccessful() {
            return lastOperation.successful;
        }
        /// <summary>Text information about the last operation performed
        /// by any serialization or deserialization method.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <returns>The content of the error in case of failure, information
        /// about the operation performed in case of success.</returns>
        public static String getLastOperationMessage() {
            return lastOperation.message;
        }
        private static void logLastOperationMessage(bool successful, String message) {
            lastOperation = new OperationStatus(successful, message + StringInvariant.NEW_LINE
                    + StringModel.STRING_RESOURCES.WARNING_BINARY_SERIALIZATION_SECURITY_RISKS);
        }
        /// <summary>Serialization of an object to byte data.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="objectToSerialize">The object for which serialization is possible.</param>
        /// <returns>The data object if the operation was successful, otherwise it returns null.</returns>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.getLastOperationMessage()"/>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.checkLastOperationWasSuccessful()"/>
        public static byte[] serializeToBytes(Object objectToSerialize) {
            if (!binarySerializationEnabled) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
                return null;
            }
            if (objectToSerialize == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_OBJECT_PROVIDED);
                return null;
            }
            try {
#if NET7_0_OR_GREATER
                byte[] data = serializeXml(objectToSerialize);
                logLastOperationMessage(true, StringModel.STRING_RESOURCES.SERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(objectToSerialize));
                return data;
#else
#pragma warning disable SYSLIB0011
                BinaryFormatter bf = new BinaryFormatter();
                using (MemoryStream ms = new MemoryStream()) {
                    lock (objectToSerialize) {
                        bf.Serialize(ms, objectToSerialize);
                        ms.Close();
                    }
#pragma warning restore SYSLIB0011
                    logLastOperationMessage(true, StringModel.STRING_RESOURCES.SERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(objectToSerialize));
                    return ms.ToArray();
                }
#endif
            } catch (Exception e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return null;
            }
        }
        /// <summary>Serialization of an object to String data.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="objectToSerialize">The object for which serialization is possible.</param>
        /// <returns>The data string if the operation was successful, otherwise it returns null.</returns>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.getLastOperationMessage()"/>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.checkLastOperationWasSuccessful()"/>
        public static String serializeToString(Object objectToSerialize) {
            byte[] data = serializeToBytes(objectToSerialize);
            if (data == null) return null;
            return Convert.ToBase64String(data);
        }
        /// <summary>Serialization of an object to a file.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="objectToSerialize">The object for which serialization is possible.</param>
        /// <param name="filePath">File path</param>
        /// <returns>true if the operation was successful, otherwise it returns false.</returns>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.getLastOperationMessage()"/>
        /// <seealso cref="org.mariuszgromada.math.mxparser.SerializationUtils.checkLastOperationWasSuccessful()"/>
        public static bool serializeToFile(Object objectToSerialize, String filePath) {
            if (!binarySerializationEnabled) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
                return false;
            }
            if (filePath == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_FILE_PATH_PROVIDED);
                return false;
            }
            if (filePath.Length == 0) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.FILE_PATH_ZERO_LENGTH_PROVIDED);
                return false;
            }
            if (objectToSerialize == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_OBJECT_PROVIDED);
                return false;
            }
            try {
#if NET7_0_OR_GREATER
                File.WriteAllBytes(filePath, serializeXml(objectToSerialize));
                logLastOperationMessage(true, StringModel.STRING_RESOURCES.SERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(objectToSerialize) + StringInvariant.COMMA_SPACE + filePath);
                return true;
#else
#pragma warning disable SYSLIB0011
                IFormatter form = new BinaryFormatter();
                using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write)) {
                    lock (objectToSerialize) {
                        form.Serialize(fs, objectToSerialize);
                        fs.Close();
                    }
#pragma warning restore SYSLIB0011
                    logLastOperationMessage(true, StringModel.STRING_RESOURCES.SERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(objectToSerialize) + StringInvariant.COMMA_SPACE + filePath);
                    return true;
                }
#endif
            } catch (Exception e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return false;
            }
        }
        /// <summary>Deserializes an object from byte data.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="data">Data object.</param>
        /// <typeparam name="T">Resulting class type.</typeparam>
        /// <returns>The deserialized object if operation was successful, otherwise it returns null.</returns>
        public static T deserializeFromBytes <T>(byte[] data) {
            if (!binarySerializationEnabled) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
                return default(T);
            }
            if (data == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_DATA_PROVIDED);
                return default(T);
            }
            try {
#if NET7_0_OR_GREATER
                T deserializedObject;
                if (!tryDeserializeXml(data, data.Length, out deserializedObject)) {
                    logLastOperationMessage(false, INVALID_RESTORED_STATE);
                    return default(T);
                }
                logLastOperationMessage(true, StringModel.STRING_RESOURCES.DESERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(deserializedObject));
                return deserializedObject;
#else
#pragma warning disable SYSLIB0011
                BinaryFormatter bf = new BinaryFormatter();
                using (MemoryStream ms = new MemoryStream()) {
                    ms.Write(data, 0, data.Length);
                    ms.Seek(0, SeekOrigin.Begin);
                    T deserializedObject = (T) bf.Deserialize(ms);
                    ms.Close();
                    logLastOperationMessage(true, StringModel.STRING_RESOURCES.DESERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(deserializedObject));
                    return deserializedObject;
                }
#pragma warning restore SYSLIB0011
#endif
            }
            catch (Exception e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return default(T);
            }
        }
        /// <summary>Deserializes an object from string data.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="data">Data object.</param>
        /// <typeparam name="T">Resulting class type.</typeparam>
        /// <returns>The deserialized object if operation was successful, otherwise it returns null.</returns>
        public static T deserializeFromString<T>(String data) {
            if (!binarySerializationEnabled) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
                return default(T);
            }
            if (data == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_DATA_PROVIDED);
                return default(T);
            }
#if NET7_0_OR_GREATER
            try {
                if (data.Length > MAX_BASE64_LENGTH)
                    throw payloadTooLarge();
                return deserializeFromBytes<T>(Convert.FromBase64String(data));
            } catch (Exception e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return default(T);
            }
#else
            byte[] decoded;
            try {
                decoded = Convert.FromBase64String(data);
            } catch (FormatException e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return default(T);
            }
            return deserializeFromBytes<T>(decoded);
#endif
        }
        /// <summary>Deserializes an object from byte data.
        ///
        /// Important - using binary serialization you confirm that
        /// you understand the security risks.
        ///
        /// WARNING: Deserializing data from an untrusted source can introduce
        /// security vulnerabilities to your application. Depending on the settings
        /// used during deserialization, untrusted data may be able to execute
        /// arbitrary code or cause a denial of service attack. Untrusted data
        /// can come from over the network from an untrusted source
        /// (e.g. any network client), or it can be manipulated/tampered by
        /// an intermediary while in transit over an unauthenticated connection,
        /// or from local storage where it may have been compromised/tampered,
        /// or from many other sources. MathParser.org-mXparser does not provide
        /// any means to authenticate data or secure it from tampering.
        /// Use an appropriate data authentication method before deserializing.
        /// Be very mindful of these attack scenarios; many projects and companies
        /// and users of serialization libraries in general have been bitten by
        /// untrusted deserialization of user data in the past.</summary>
        /// <param name="filePath">File path.</param>
        /// <typeparam name="T">Resulting class type.</typeparam>
        /// <returns>The deserialized object if operation was successful, otherwise it returns null.</returns>
        public static T deserializeFromFile<T>(String filePath) {
            if (!binarySerializationEnabled) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.BINARY_SERIALIZATION_DISABLED);
                return default(T);
            }
            if (filePath == null) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.NULL_FILE_PATH_PROVIDED);
                return default(T);
            }
            if (filePath.Length == 0) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.FILE_PATH_ZERO_LENGTH_PROVIDED);
                return default(T);
            }
            if (Directory.Exists(filePath)) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.FILE_PATH_IS_NOT_A_FILE + StringInvariant.SPACE + filePath);
                return default(T);
            }
            if (!File.Exists(filePath)) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.FILE_PATH_NOT_EXISTS + StringInvariant.SPACE + filePath);
                return default(T);
            }
            try {
#if NET7_0_OR_GREATER
                T deserializedObject;
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                using (BoundedMemoryStream buffer = new BoundedMemoryStream()) {
                    if (fs.CanSeek && fs.Length > MAX_PAYLOAD_BYTES)
                        throw payloadTooLarge();
                    fs.CopyTo(buffer);
                    if (!tryDeserializeXml(buffer.GetBuffer(), (int)buffer.Length, out deserializedObject)) {
                        logLastOperationMessage(false, INVALID_RESTORED_STATE);
                        return default(T);
                    }
                }
                logLastOperationMessage(true, StringModel.STRING_RESOURCES.DESERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(deserializedObject) + StringInvariant.COMMA_SPACE + filePath);
                return deserializedObject;
#else
#pragma warning disable SYSLIB0011
                IFormatter form = new BinaryFormatter();
                using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read)) {
                    T deserializedObject = (T) form.Deserialize(fs);
                    fs.Close();
                    logLastOperationMessage(true, StringModel.STRING_RESOURCES.DESERIALIZATION_PERFORMED + StringInvariant.SPACE + StringUtils.getSimpleName(deserializedObject) + StringInvariant.COMMA_SPACE + filePath);
                    return deserializedObject;
                }
#pragma warning restore SYSLIB0011
#endif
            }
            catch (Exception e) {
                logLastOperationMessage(false, StringModel.STRING_RESOURCES.EXCEPTION + StringInvariant.COLON_SPACE + StringUtils.getSimpleName(e) + StringInvariant.COMMA_SPACE + e.Message);
                return default(T);
            }
        }
#if NET7_0_OR_GREATER
        private const int MAX_PAYLOAD_BYTES = 64 * 1024 * 1024;
        private const int MAX_BASE64_LENGTH = ((MAX_PAYLOAD_BYTES + 2) / 3) * 4;
        private const int MAX_GRAPH_ITEMS = 1000000;
        private static readonly byte[] XML_HEADER = { (byte) 'M', (byte) 'X', (byte) 'P', (byte) 'S', 1 };
        private static readonly Encoding XML_ENCODING = new UTF8Encoding(false, true);
        private static readonly XmlDictionaryReaderQuotas XML_QUOTAS = new XmlDictionaryReaderQuotas {
            MaxDepth = 128,
            MaxStringContentLength = MAX_PAYLOAD_BYTES,
            MaxArrayLength = MAX_PAYLOAD_BYTES,
            MaxBytesPerRead = 16 * 1024,
            MaxNameTableCharCount = 256 * 1024
        };
        private static readonly Type[] PARSER_TYPES = {
            typeof(PrimitiveElement), typeof(Expression), typeof(Argument), typeof(RecursiveArgument), typeof(Function),
            typeof(Constant), typeof(CalcStepsRegister), typeof(CalcStepRecord), typeof(CalcStepRecord.StepType),
            typeof(Token), typeof(KeyWord)
        };

        private static DataContractSerializer createXmlSerializer(Type rootType) {
            List<Type> knownTypes = new List<Type>(PARSER_TYPES);
            if (rootType != typeof(object) && !rootType.IsAbstract && !rootType.IsInterface
                    && !knownTypes.Contains(rootType) && !ExtensionResolver.isExtensionType(rootType))
                knownTypes.Add(rootType);
            return new DataContractSerializer(typeof(object), new DataContractSerializerSettings {
                KnownTypes = knownTypes,
                PreserveObjectReferences = true,
                MaxItemsInObjectGraph = MAX_GRAPH_ITEMS,
                DataContractResolver = new ExtensionResolver()
            });
        }

        private static byte[] serializeXml(object value) {
            using (BoundedMemoryStream buffer = new BoundedMemoryStream()) {
                buffer.Write(XML_HEADER);
                lock (value) {
                    using (XmlDictionaryWriter writer = XmlDictionaryWriter.CreateTextWriter(buffer, XML_ENCODING, false))
                        createXmlSerializer(value.GetType()).WriteObject(writer, value);
                }
                byte[] data = buffer.ToArray();
                // Check writer output against the reader's structural quotas without restoring objects.
                using (XmlDictionaryReader reader = openXml(data, data.Length)) {
                    while (reader.Read()) { }
                }
                return data;
            }
        }

        private const String INVALID_RESTORED_STATE = "Invalid mXparser serialization state.";

        [ThreadStatic]
        private static bool invalidRestoredState;

        internal static void rejectRestoredParserState() {
            invalidRestoredState = true;
        }

        private static bool tryDeserializeXml<T>(byte[] data, int length, out T value) {
            bool previous = invalidRestoredState;
            invalidRestoredState = false;
            value = default(T);
            try {
                using (XmlDictionaryReader reader = openXml(data, length)) {
                    object restored = createXmlSerializer(typeof(T)).ReadObject(reader);
                    if (invalidRestoredState) return false;
                    if (restored == null)
                        throw new SerializationException("Deserialized object is null.");
                    value = (T)restored;
                    if (reader.MoveToContent() != XmlNodeType.None)
                        throw new SerializationException("Unexpected content after the serialization document.");
                    return true;
                }
            } finally {
                invalidRestoredState = previous;
            }
        }

        private static XmlDictionaryReader openXml(byte[] data, int length) {
            if (length > MAX_PAYLOAD_BYTES)
                throw payloadTooLarge();
            if (length < XML_HEADER.Length || !data.AsSpan(0, XML_HEADER.Length).SequenceEqual(XML_HEADER))
                throw new SerializationException("Unknown or unsupported mXparser serialization format.");
            return XmlDictionaryReader.CreateTextReader(data, XML_HEADER.Length, length - XML_HEADER.Length, XML_ENCODING, XML_QUOTAS, null);
        }

        private static SerializationException payloadTooLarge() {
            return new SerializationException("The serialized data exceeds the maximum supported size.");
        }

        private sealed class BoundedMemoryStream : MemoryStream {
            public override void Write(byte[] buffer, int offset, int count) {
                if (count > MAX_PAYLOAD_BYTES - Position)
                    throw payloadTooLarge();
                base.Write(buffer, offset, count);
            }

            public override void Write(ReadOnlySpan<byte> buffer) {
                if (buffer.Length > MAX_PAYLOAD_BYTES - Position)
                    throw payloadTooLarge();
                base.Write(buffer);
            }

            public override void WriteByte(byte value) {
                if (Position >= MAX_PAYLOAD_BYTES)
                    throw payloadTooLarge();
                base.WriteByte(value);
            }

            public override void SetLength(long value) {
                if (value > MAX_PAYLOAD_BYTES)
                    throw payloadTooLarge();
                base.SetLength(value);
            }
        }

        private sealed class ExtensionResolver : DataContractResolver {
            private readonly XmlDictionary names = new XmlDictionary();
            private Dictionary<XmlQualifiedName, List<Type>> contracts;

            internal static bool isExtensionType(Type type) {
                return typeof(ArgumentExtension).IsAssignableFrom(type)
                    || typeof(FunctionExtension).IsAssignableFrom(type)
                    || typeof(FunctionExtensionVariadic).IsAssignableFrom(type);
            }

            private static bool isExtension(Type type) {
                return !type.IsAbstract && !type.ContainsGenericParameters
                    && isExtensionType(type)
                    && (type.IsDefined(typeof(SerializableAttribute), false)
                        || type.IsDefined(typeof(DataContractAttribute), false));
            }

            public override bool TryResolveType(Type type, Type declaredType, DataContractResolver knownTypeResolver,
                    out XmlDictionaryString typeName, out XmlDictionaryString typeNamespace) {
                if (!isExtension(type))
                    return knownTypeResolver.TryResolveType(type, declaredType, null, out typeName, out typeNamespace);
                XmlQualifiedName contract = new XsdDataContractExporter().GetSchemaTypeName(type);
                Type knownType = knownTypeResolver.ResolveName(contract.Name, contract.Namespace, declaredType, null);
                if ((knownType != null && knownType != type) || findExtension(contract, declaredType) != type)
                    throw new SerializationException("The extension type is unavailable or shares a serialization contract: " + type.FullName);
                typeName = names.Add(contract.Name);
                typeNamespace = names.Add(contract.Namespace);
                return true;
            }

            public override Type ResolveName(string typeName, string typeNamespace, Type declaredType,
                    DataContractResolver knownTypeResolver) {
                Type knownType = knownTypeResolver.ResolveName(typeName, typeNamespace, declaredType, null);
                return knownType ?? findExtension(new XmlQualifiedName(typeName, typeNamespace), declaredType);
            }

            private Type findExtension(XmlQualifiedName name, Type declaredType) {
                contracts ??= collectContracts();
                if (!contracts.TryGetValue(name, out List<Type> candidates))
                    return null;
                Type match = null;
                foreach (Type candidate in candidates) {
                    if (declaredType != null && !declaredType.IsAssignableFrom(candidate))
                        continue;
                    if (match != null && match != candidate)
                        throw new SerializationException("Ambiguous extension serialization contract: " + name);
                    match = candidate;
                }
                return match;
            }

            private static Dictionary<XmlQualifiedName, List<Type>> collectContracts() {
                Dictionary<XmlQualifiedName, List<Type>> result = new Dictionary<XmlQualifiedName, List<Type>>();
                XsdDataContractExporter exporter = new XsdDataContractExporter();
                foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies()) {
                    if (assembly.IsDynamic)
                        continue;
                    Type[] types;
                    try {
                        types = assembly.GetTypes();
                    } catch (ReflectionTypeLoadException e) {
                        types = e.Types ?? Array.Empty<Type>();
                    }
                    foreach (Type type in types) {
                        if (type == null)
                            continue;
                        XmlQualifiedName name;
                        try {
                            if (!isExtension(type))
                                continue;
                            name = exporter.GetSchemaTypeName(type);
                        } catch (Exception e) when (e is InvalidDataContractException || e is TypeLoadException
                                || e is FileNotFoundException || e is FileLoadException) {
                            continue;
                        }
                        if (name.IsEmpty)
                            continue;
                        if (!result.TryGetValue(name, out List<Type> candidates)) {
                            candidates = new List<Type>();
                            result.Add(name, candidates);
                        }
                        candidates.Add(type);
                    }
                }
                return result;
            }
        }
#endif
    }
}
