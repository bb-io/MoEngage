# Blackbird.io MoEngage

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

MoEngage is a customer engagement platform. Marketing teams use it to build and send email campaigns, and to manage reusable email templates and content blocks.

## Before setting up

Before you can connect you need to make sure that:

- You have a MoEngage account with access to the workspace you want to connect.
- You can open **Settings > Account > API keys** in MoEngage. The workspace ID and all API keys are on that page.
- The locales you translate into exist in MoEngage under **Settings > Advanced settings > Locales**. This is only needed for email campaigns.

MoEngage uses a different API key for each type of content, so you need three keys:

| Connection field | Key in MoEngage | Used for |
| --- | --- | --- |
| **Campaigns API key** | A key made with **Create new key** that can read and manage campaigns | Email campaigns |
| **Campaign report API key (legacy)** | **Campaign report/Business events/Custom templates/Catalog API/Inform Report** | Locales and content blocks |
| **Data API key (legacy)** | **Data** | Email templates |

## Connecting

1. Navigate to apps and search for **MoEngage**.
2. Click _Add Connection_.
3. Name your connection for future reference, for example 'My MoEngage workspace'.
4. Select your **Data center**. It is the number in the address of your dashboard: for `https://dashboard-01.moengage.com` it is 01.
5. Fill in the **Workspace ID** and the three API keys.
6. Fill in the **User email**. MoEngage shows it as the author of everything created or updated through this connection.
7. Click _Connect_.
8. Confirm that the connection has appeared and the status is _Connected_. If a key is not accepted, the message names it.

## Content types

| Content type | How translations are stored |
| --- | --- |
| Email campaign | In the same campaign, under the selected locale. Only draft campaigns can be updated, and every locale of the campaign must have a from address. |
| Email template | In a separate template named `{original name}_{locale}`. |
| Content block | In a separate content block named `{original name}_{locale}`. |

Locales are always entered by their name, for example `es-MX`. Use `default` for the default locale of a campaign.

A downloaded file remembers where it came from, so you can upload it without selecting the content again. You can also upload it as another content type, for example download an email template and upload it as a content block.

## Actions

### Content

These actions work with all content types.

- **Search content** finds email campaigns, email templates and content blocks. Drafts are included unless you turn on _Exclude drafts_.
- **Download content** saves the content as an HTML file for translation.
- **Upload content** uploads a translated HTML or XLIFF file. It returns the file with a reference to the updated content.

Advanced settings:

- **Default locale language**: The language of the default locale of an email campaign, for example `en-US`. MoEngage only calls it 'default', so fill this in to have the right source language in the file.
- **Content type** (upload): Uploads the content as another type than it was downloaded from.
- **Content ID** (upload): Updates this content instead of the campaign from the file, or the template or content block found by name.

### Campaign emails

- **Search campaign emails** finds email campaigns.
- **Download campaign email** saves the email of one locale and variation as an HTML file.
- **Upload campaign email** adds the translation to a draft campaign under the selected locale. A new locale starts as a copy of the default one, so settings such as the from address are kept.

Advanced settings:

- **Include child campaigns** and **Include archived** (search): Both are off by default.
- **Variation**: The variation of an A/B test. When you download without it, the first variation is used. Upload each variation separately. Variations you have not uploaded yet keep the text of the default locale.
- **Include subject** and **Include preview text**: Both are on by default.
- **Include sender name**: Off by default, so the sender name stays as it is in the campaign.
- **New campaign name**: Renames the campaign during the upload. See the note about tags below.
- **Email editor**: Emails made with the drag and drop editor are uploaded as custom HTML and open in the Ace editor, unless you select Froala.

### Email templates

- **Search email templates** finds email templates. Archived templates are left out unless you turn on _Include archived_.
- **Download email template** saves a template as an HTML file.
- **Upload email template** creates a template, or overwrites the one with the same name.

Advanced settings:

- **Include subject**: On by default.
- **Include sender name**: Off by default, so the translation keeps the sender name of the original template.
- **Template name**: Used instead of `{original name}_{locale}`. MoEngage only accepts letters, numbers and underscores and up to 50 characters, so `es-MX` becomes `es_MX`.
- **Attachment URLs**: Replaces the attachments. When empty, the attachments of the original template are kept.

> Overwriting email templates is not enabled in MoEngage by default. Ask MoEngage support to turn on the template update API for your workspace.

### Content blocks

- **Search content blocks** finds content blocks.
- **Download content block** saves a content block as an HTML file.
- **Upload content block** creates a content block, or overwrites the one with the same name.

Advanced settings:

- **Include description**: Off by default.
- **Status**: New content blocks are drafts and existing ones keep their status, unless you select a status.

A new content block is available to the same teams as the original. Tags are not copied, so translations do not start the _On tag added_ event.

### Tags

- **Add tags** adds tags and tells you which were added and which were already there.
- **Remove tags** removes tags and tells you which were removed and which were not found. The last tag of an email campaign can only be removed in MoEngage.

Use tags that already exist in MoEngage. Email campaigns do not accept new ones.

Email templates do not have tags. Email campaigns use tag names. Content blocks use tag IDs, because MoEngage does not share the names of their tags. The list shows which content blocks use each tag.

## Events

- **On content created or updated** starts a flight for each email campaign, email template or content block that was created or updated since the last check.
- **On tag added** starts a flight for each email campaign or content block that got a new tag since the last check.

You can filter both events by content type, name, tag and creation date, and exclude drafts.

> Uploading a translation also updates content. Use a filter in **On content created or updated**, such as _Name contains_, to prevent your translations from starting the same bird again. For campaigns you can remove that text from the name with _New campaign name_.

## Known limitations

- **Tags of email campaigns**: MoEngage only reports the tags a campaign had when its draft was first saved. Tags changed later in the dashboard are not visible to **On tag added**, **Search content** and the tag actions. **Add tags**, **Remove tags** and _New campaign name_ can overwrite tags that were changed in the dashboard. As a workaround, add a word to the campaign name and use **On content created or updated** with _Name contains_, or duplicate the campaign after its tags are set.
- **Email templates**: The preview text and older versions of a template are not available.
- **Flows and cards** are not supported. Use content blocks in them and translate the content blocks.
- **Push, SMS and in-app campaigns** are not supported. Use content blocks for this content.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
