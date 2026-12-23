# Thetis coding conventions

Before editing, check how nearby code names and formats similar members. Follow
the conventions in the file or class you are changing.

- Use `snake_case` for multiword local variables and parameters, such as
  `band_index` and `sample_rate`.
- Prefix private fields, including static and readonly fields, with a single
  underscore. Use `_snake_case` for multiword names, such as `_frequency_hz`
  and `_rx1_squelch_state`.
- Start private method and function names with a lowercase letter. Match the
  surrounding style, such as `getYAxisStepDb()` or `provide_variables()`.
- Follow the existing naming patterns for public members, controls and event
  handlers. Preserve names required by overrides, interfaces and native APIs.

Apply these rules to new code. Keep changes focused and leave unrelated names
and formatting alone. Check the diff for consistency before finishing.
