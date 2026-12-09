import eslint from '@eslint/js';
import tseslint from 'typescript-eslint';
import angular from 'angular-eslint';

export default tseslint.config(
  {
    files: ['src/**/*.ts'],
    extends: [
      eslint.configs.recommended,
      ...tseslint.configs.recommended,
      ...angular.configs.tsRecommended
    ],
    rules: {
      '@angular-eslint/component-selector': [
        'error',
        { type: 'element', prefix: 'kairo', style: 'kebab-case' }
      ],
      '@angular-eslint/directive-selector': [
        'error',
        { type: 'attribute', prefix: 'kairo', style: 'camelCase' }
      ],
      '@typescript-eslint/no-explicit-any': 'warn'
    }
  }
);
