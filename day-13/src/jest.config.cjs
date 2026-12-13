module.exports = {
    preset: 'ts-jest/presets/default-esm',
    testEnvironment: 'node',
    extensionsToTreatAsEsm: ['.ts'],

    moduleNameMapper: {},

    globals: {
        'ts-jest': {
            useESM: true,
            diagnostics: {
                ignoreCodes: [151002]
            }
        }
    },

    clearMocks: true,
    verbose: true
};