#include "FuzzTestApi.hpp"

namespace fuzztest {

    // The catalog identity is followed by the exact overload selected in the C++ public headers.
    void registerMethodsC(ApiTable& table) {

        // mathcollection.PrimesCache
        addApi(table, "mathcollection.PrimesCache#getCacheStatus()Z",
            static_cast<bool (mathcollection::PrimesCache::*)() const>(&mathcollection::PrimesCache::getCacheStatus));
        addApi(table, "mathcollection.PrimesCache#getComputingTime()D",
            static_cast<double (mathcollection::PrimesCache::*)() const>(&mathcollection::PrimesCache::getComputingTime));
        addApi(table, "mathcollection.PrimesCache#getMaxNumInCache()I",
            static_cast<int (mathcollection::PrimesCache::*)() const>(&mathcollection::PrimesCache::getMaxNumInCache));
        addApi(table, "mathcollection.PrimesCache#getNumberOfPrimes()I",
            static_cast<int (mathcollection::PrimesCache::*)() const>(&mathcollection::PrimesCache::getNumberOfPrimes));
        addApi(table, "mathcollection.PrimesCache#isInitSuccessful()Z",
            static_cast<bool (mathcollection::PrimesCache::*)() const>(&mathcollection::PrimesCache::isInitSuccessful));
        addApi(table, "mathcollection.PrimesCache#primeTest(I)I",
            static_cast<int (mathcollection::PrimesCache::*)(int) const>(&mathcollection::PrimesCache::primeTest));

        // mathcollection.ProbabilityDistributions
        addApi(table, "mathcollection.ProbabilityDistributions#cdfChiSquared(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::cdfChiSquared));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfChiSquaredWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::cdfChiSquaredWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfNormal(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::cdfNormal));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfSnedecordF(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::cdfSnedecordF));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfSnedecordFWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::ProbabilityDistributions::cdfSnedecordFWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfStudentT(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::cdfStudentT));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfStudentTWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::cdfStudentTWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#cdfUniformContinuous(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::cdfUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#getRandomVariableValue(I)D",
            static_cast<double (*)(int)>(&mathcollection::ProbabilityDistributions::getRandomVariableValue));
        addApi(table, "mathcollection.ProbabilityDistributions#getRandomVariableValueWithCancel(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::ProbabilityDistributions::getRandomVariableValueWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfChiSquared(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::pdfChiSquared));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfChiSquaredWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::pdfChiSquaredWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfNormal(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::pdfNormal));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfSnedecordF(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::pdfSnedecordF));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfSnedecordFWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::ProbabilityDistributions::pdfSnedecordFWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfStudentT(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::pdfStudentT));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfStudentTWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::pdfStudentTWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#pdfUniformContinuous(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::pdfUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#qntChiSquared(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::qntChiSquared));
        addApi(table, "mathcollection.ProbabilityDistributions#qntChiSquaredWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::qntChiSquaredWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#qntNormal(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::qntNormal));
        addApi(table, "mathcollection.ProbabilityDistributions#qntSnedecordF(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::qntSnedecordF));
        addApi(table, "mathcollection.ProbabilityDistributions#qntSnedecordFWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::ProbabilityDistributions::qntSnedecordFWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#qntStudentT(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::qntStudentT));
        addApi(table, "mathcollection.ProbabilityDistributions#qntStudentTWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::qntStudentTWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#qntUniformContinuous(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::ProbabilityDistributions::qntUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#randomUniformContinuous()D",
            static_cast<double (*)()>(&mathcollection::ProbabilityDistributions::randomUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#rndChiSquared(D)D",
            static_cast<double (*)(double)>(&mathcollection::ProbabilityDistributions::rndChiSquared));
        addApi(table, "mathcollection.ProbabilityDistributions#rndChiSquaredWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::ProbabilityDistributions::rndChiSquaredWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#rndIndex(I)I",
            static_cast<int (*)(int)>(&mathcollection::ProbabilityDistributions::rndIndex));
        addApi(table, "mathcollection.ProbabilityDistributions#rndIndex(ILjava/util/Random;)I",
            static_cast<int (*)(int, const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndIndex));
        addApi(table, "mathcollection.ProbabilityDistributions#rndInteger()I",
            static_cast<double (*)()>(&mathcollection::ProbabilityDistributions::rndInteger));
        addApi(table, "mathcollection.ProbabilityDistributions#rndInteger(DDLjava/util/Random;)D",
            static_cast<double (*)(double, double, const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndInteger));
        addApi(table, "mathcollection.ProbabilityDistributions#rndInteger(II)D",
            static_cast<double (*)(int, int)>(&mathcollection::ProbabilityDistributions::rndInteger));
        addApi(table, "mathcollection.ProbabilityDistributions#rndInteger(IILjava/util/Random;)D",
            static_cast<double (*)(int, int, const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndInteger));
        addApi(table, "mathcollection.ProbabilityDistributions#rndInteger(Ljava/util/Random;)I",
            static_cast<double (*)(const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndInteger));
        addApi(table, "mathcollection.ProbabilityDistributions#rndNormal(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::rndNormal));
        addApi(table, "mathcollection.ProbabilityDistributions#rndNormal(DDLjava/util/Random;)D",
            static_cast<double (*)(double, double, const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndNormal));
        addApi(table, "mathcollection.ProbabilityDistributions#rndNormalWithCancel(DDLjava/util/Random;I)D",
            static_cast<double (*)(double, double, const RandomPtr &, int)>(&mathcollection::ProbabilityDistributions::rndNormalWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#rndSnedecordF(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::rndSnedecordF));
        addApi(table, "mathcollection.ProbabilityDistributions#rndSnedecordFWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::ProbabilityDistributions::rndSnedecordFWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#rndStudentT(D)D",
            static_cast<double (*)(double)>(&mathcollection::ProbabilityDistributions::rndStudentT));
        addApi(table, "mathcollection.ProbabilityDistributions#rndStudentTWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::ProbabilityDistributions::rndStudentTWithCancel));
        addApi(table, "mathcollection.ProbabilityDistributions#rndUniformContinuous(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::ProbabilityDistributions::rndUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#rndUniformContinuous(DDLjava/util/Random;)D",
            static_cast<double (*)(double, double, const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndUniformContinuous));
        addApi(table, "mathcollection.ProbabilityDistributions#rndUniformContinuous(Ljava/util/Random;)D",
            static_cast<double (*)(const RandomPtr &)>(&mathcollection::ProbabilityDistributions::rndUniformContinuous));

        // mathcollection.SpecialFunctions
        addApi(table, "mathcollection.SpecialFunctions#beta(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::beta));
        addApi(table, "mathcollection.SpecialFunctions#betaWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::betaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#diGamma(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::diGamma));
        addApi(table, "mathcollection.SpecialFunctions#diGammaWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::diGammaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#erf(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::erf));
        addApi(table, "mathcollection.SpecialFunctions#erfInv(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::erfInv));
        addApi(table, "mathcollection.SpecialFunctions#erfc(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::erfc));
        addApi(table, "mathcollection.SpecialFunctions#erfcInv(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::erfcInv));
        addApi(table, "mathcollection.SpecialFunctions#exponentialIntegralEi(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::exponentialIntegralEi));
        addApi(table, "mathcollection.SpecialFunctions#exponentialIntegralEiWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::exponentialIntegralEiWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#gamma(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::gamma));
        addApi(table, "mathcollection.SpecialFunctions#gammaWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::gammaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#hypergeometricF(DDDDDD)D",
            static_cast<double (*)(double, double, double, double, double, double)>(&mathcollection::SpecialFunctions::hypergeometricF));
        addApi(table, "mathcollection.SpecialFunctions#hypergeometricFWithCancel(DDDDDDI)D",
            static_cast<double (*)(double, double, double, double, double, double, int)>(&mathcollection::SpecialFunctions::hypergeometricFWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#incompleteBeta(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::SpecialFunctions::incompleteBeta));
        addApi(table, "mathcollection.SpecialFunctions#incompleteBetaWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::SpecialFunctions::incompleteBetaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#incompleteGammaLower(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::incompleteGammaLower));
        addApi(table, "mathcollection.SpecialFunctions#incompleteGammaLowerWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::incompleteGammaLowerWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#incompleteGammaUpper(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::incompleteGammaUpper));
        addApi(table, "mathcollection.SpecialFunctions#incompleteGammaUpperWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::incompleteGammaUpperWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#inverseRegularizedBeta(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::SpecialFunctions::inverseRegularizedBeta));
        addApi(table, "mathcollection.SpecialFunctions#inverseRegularizedBetaWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::SpecialFunctions::inverseRegularizedBetaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#inverseRegularizedGammaLowerP(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::inverseRegularizedGammaLowerP));
        addApi(table, "mathcollection.SpecialFunctions#inverseRegularizedGammaLowerPWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::inverseRegularizedGammaLowerPWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#lambertW(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::lambertW));
        addApi(table, "mathcollection.SpecialFunctions#lambertWWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::lambertWWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#lanchosGamma(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::lanchosGamma));
        addApi(table, "mathcollection.SpecialFunctions#lanchosGammaWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::lanchosGammaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#logBeta(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::logBeta));
        addApi(table, "mathcollection.SpecialFunctions#logBetaWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::logBetaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#logGamma(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::logGamma));
        addApi(table, "mathcollection.SpecialFunctions#logGammaWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::logGammaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#logarithmicIntegralLi(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::logarithmicIntegralLi));
        addApi(table, "mathcollection.SpecialFunctions#logarithmicIntegralLiWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::logarithmicIntegralLiWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#offsetLogarithmicIntegralLi(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::offsetLogarithmicIntegralLi));
        addApi(table, "mathcollection.SpecialFunctions#offsetLogarithmicIntegralLiWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::offsetLogarithmicIntegralLiWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#regularizedBeta(DDD)D",
            static_cast<double (*)(double, double, double)>(&mathcollection::SpecialFunctions::regularizedBeta));
        addApi(table, "mathcollection.SpecialFunctions#regularizedBetaWithCancel(DDDI)D",
            static_cast<double (*)(double, double, double, int)>(&mathcollection::SpecialFunctions::regularizedBetaWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#regularizedGammaLowerP(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::regularizedGammaLowerP));
        addApi(table, "mathcollection.SpecialFunctions#regularizedGammaLowerPWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::regularizedGammaLowerPWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#regularizedGammaUpperQ(DD)D",
            static_cast<double (*)(double, double)>(&mathcollection::SpecialFunctions::regularizedGammaUpperQ));
        addApi(table, "mathcollection.SpecialFunctions#regularizedGammaUpperQWithCancel(DDI)D",
            static_cast<double (*)(double, double, int)>(&mathcollection::SpecialFunctions::regularizedGammaUpperQWithCancel));
        addApi(table, "mathcollection.SpecialFunctions#sgnGamma(D)D",
            static_cast<double (*)(double)>(&mathcollection::SpecialFunctions::sgnGamma));
        addApi(table, "mathcollection.SpecialFunctions#sgnGammaWithCancel(DI)D",
            static_cast<double (*)(double, int)>(&mathcollection::SpecialFunctions::sgnGammaWithCancel));

        // mathcollection.SpecialValueTrigonometric
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueAcos(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueAcos));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueAcsc(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueAcsc));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueActan(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueActan));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueAsec(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueAsec));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueAsin(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueAsin));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueAtan(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValue;",
            static_cast<SpecialValuePtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueAtan));
        addApi(table, "mathcollection.SpecialValueTrigonometric#getSpecialValueTrigonometric(D)Lorg/mariuszgromada/math/mxparser/mathcollection/SpecialValueTrigonometric;",
            static_cast<SpecialValueTrigonometricPtr (*)(double)>(&mathcollection::SpecialValueTrigonometric::getSpecialValueTrigonometric));

        // mathcollection.Statistics
        addApi(table, "mathcollection.Statistics#avg(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::Statistics::avg));
        addApi(table, "mathcollection.Statistics#avg([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::Statistics::avg));
        addApi(table, "mathcollection.Statistics#avgWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::Statistics::avgWithCancel));
        addApi(table, "mathcollection.Statistics#avgWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::Statistics::avgWithCancel));
        addApi(table, "mathcollection.Statistics#median([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::Statistics::median));
        addApi(table, "mathcollection.Statistics#medianWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::Statistics::medianWithCancel));
        addApi(table, "mathcollection.Statistics#mode([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::Statistics::mode));
        addApi(table, "mathcollection.Statistics#modeWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::Statistics::modeWithCancel));
        addApi(table, "mathcollection.Statistics#std(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::Statistics::std));
        addApi(table, "mathcollection.Statistics#std([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::Statistics::std));
        addApi(table, "mathcollection.Statistics#stdWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::Statistics::stdWithCancel));
        addApi(table, "mathcollection.Statistics#stdWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::Statistics::stdWithCancel));
        addApi(table, "mathcollection.Statistics#var(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDD)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double)>(&mathcollection::Statistics::var));
        addApi(table, "mathcollection.Statistics#var([D)D",
            static_cast<double (*)(const ArrayPtr<double> &)>(&mathcollection::Statistics::var));
        addApi(table, "mathcollection.Statistics#varWithCancel(Lorg/mariuszgromada/math/mxparser/Expression;Lorg/mariuszgromada/math/mxparser/Argument;DDDI)D",
            static_cast<double (*)(const ExpressionPtr &, const ArgumentPtr &, double, double, double, int)>(&mathcollection::Statistics::varWithCancel));
        addApi(table, "mathcollection.Statistics#varWithCancel([DI)D",
            static_cast<double (*)(const ArrayPtr<double> &, int)>(&mathcollection::Statistics::varWithCancel));

        // mathcollection.Units
        addApi(table, "mathcollection.Units#getUnitValue(I)D",
            static_cast<double (*)(int)>(&mathcollection::Units::getUnitValue));

        // parsertokens.Token
        addApi(table, "parsertokens.Token#clone()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(const TokenPtr &)>(&parsertokens::Token::clone));
        addApi(table, "parsertokens.Token#clone(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(const TokenPtr &)>(&parsertokens::Token::clone));
        addApi(table, "parsertokens.Token#getTokenTypeDescription(I)Ljava/lang/String;",
            static_cast<StringPtr (*)(int)>(&parsertokens::Token::getTokenTypeDescription));
        addApi(table, "parsertokens.Token#isBinaryOperator()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isBinaryOperator));
        addApi(table, "parsertokens.Token#isBinaryOperator(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isBinaryOperator));
        addApi(table, "parsertokens.Token#isIdentifier()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isIdentifier));
        addApi(table, "parsertokens.Token#isIdentifier(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isIdentifier));
        addApi(table, "parsertokens.Token#isLeftParenthesis()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isLeftParenthesis));
        addApi(table, "parsertokens.Token#isLeftParenthesis(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isLeftParenthesis));
        addApi(table, "parsertokens.Token#isNumber()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isNumber));
        addApi(table, "parsertokens.Token#isNumber(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isNumber));
        addApi(table, "parsertokens.Token#isParameterSeparator()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isParameterSeparator));
        addApi(table, "parsertokens.Token#isParameterSeparator(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isParameterSeparator));
        addApi(table, "parsertokens.Token#isRightParenthesis()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isRightParenthesis));
        addApi(table, "parsertokens.Token#isRightParenthesis(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isRightParenthesis));
        addApi(table, "parsertokens.Token#isSpecialTokenName()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isSpecialTokenName));
        addApi(table, "parsertokens.Token#isSpecialTokenName(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isSpecialTokenName));
        addApi(table, "parsertokens.Token#isUnaryLeftOperator()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnaryLeftOperator));
        addApi(table, "parsertokens.Token#isUnaryLeftOperator(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnaryLeftOperator));
        addApi(table, "parsertokens.Token#isUnaryRightOperator()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnaryRightOperator));
        addApi(table, "parsertokens.Token#isUnaryRightOperator(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnaryRightOperator));
        addApi(table, "parsertokens.Token#isUnicodeRootOperator()Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnicodeRootOperator));
        addApi(table, "parsertokens.Token#isUnicodeRootOperator(Lorg/mariuszgromada/math/mxparser/parsertokens/Token;)Z",
            static_cast<bool (*)(const TokenPtr &)>(&parsertokens::Token::isUnicodeRootOperator));
        addApi(table, "parsertokens.Token#makeArgumentToken(Ljava/lang/String;IID)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(const StringPtr &, int, int, double)>(&parsertokens::Token::makeArgumentToken));
        addApi(table, "parsertokens.Token#makeCommaToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeCommaToken));
        addApi(table, "parsertokens.Token#makeCommaToken(I)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(int)>(&parsertokens::Token::makeCommaToken));
        addApi(table, "parsertokens.Token#makeDerToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeDerToken));
        addApi(table, "parsertokens.Token#makeDerToken(I)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(int)>(&parsertokens::Token::makeDerToken));
        addApi(table, "parsertokens.Token#makeLeftParenthesisToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeLeftParenthesisToken));
        addApi(table, "parsertokens.Token#makeLeftParenthesisToken(I)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(int)>(&parsertokens::Token::makeLeftParenthesisToken));
        addApi(table, "parsertokens.Token#makeMultiplyToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeMultiplyToken));
        addApi(table, "parsertokens.Token#makeNumberToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeNumberToken));
        addApi(table, "parsertokens.Token#makeNumberToken(DI)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(double, int)>(&parsertokens::Token::makeNumberToken));
        addApi(table, "parsertokens.Token#makeRightParenthesisToken()Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)()>(&parsertokens::Token::makeRightParenthesisToken));
        addApi(table, "parsertokens.Token#makeRightParenthesisToken(I)Lorg/mariuszgromada/math/mxparser/parsertokens/Token;",
            static_cast<TokenPtr (*)(int)>(&parsertokens::Token::makeRightParenthesisToken));
    }
}
