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
- **Include sender name**: Off by default, so your sender name, for example your brand name, is not translated and stays as it is in the campaign. Turn it on if you want to translate it.
- **New campaign name**: Renames the campaign during the upload. This can overwrite tags, see [known limitations](#known-limitations).
- **Email editor**: Emails made with the drag and drop editor are uploaded as custom HTML and open in the Ace editor, unless you select Froala.

### Email templates

- **Search email templates** finds email templates. Archived templates are left out unless you turn on _Include archived_.
- **Download email template** saves a template as an HTML file.
- **Upload email template** creates a template, or overwrites the one with the same name.

Advanced settings:

- **Include subject**: On by default.
- **Include sender name**: Off by default, so your sender name is not translated and stays the same as in the original template. Turn it on if you want to translate it.
- **Template name**: Used instead of `{original name}_{locale}`. MoEngage only accepts letters, numbers and underscores and up to 50 characters, so `es-MX` becomes `es_MX`.
- **Attachment URLs**: Replaces the attachments. When empty, the attachments of the original template are kept.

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

- **On content created or updated** starts a flight for each email template or content block that was created or updated since the last check, and for each new email campaign.
- **On tag added** starts a flight for each email campaign or content block that got a new tag since the last check.

You can filter both events by content type, name, tag and creation date, and exclude drafts.

> Read the [known limitations](#known-limitations) before you use events. Not every change in MoEngage starts a bird, and uploaded translations can start the same bird again.

## Known limitations

Most of these limitations come from the MoEngage API, and the app does not work around them.

### Events

- **Changes to campaign drafts do not start a bird.** MoEngage does not tell us when a draft was changed. **On content created or updated** only starts for new campaign drafts, not when you edit or rename an existing one.
- **A translation can start the same bird again.** Translated email templates and content blocks are saved as separate copies, and **On content created or updated** sees them as new or updated content. A _Name contains_ filter does not stop this by default, because the name of the copy includes the original name.
- **Later changes to campaign tags are not visible.** MoEngage only shares the tags a campaign had when its draft was first saved. Tags you change in MoEngage after that do not start **On tag added** and are not found by **Search content**. **Add tags**, **Remove tags** and _New campaign name_ can also overwrite them. Set the tags before you save the draft for the first time. Content blocks do not have this problem.

### Email campaigns

- **Every locale needs a 'From' email address.** If it is missing in even one locale, MoEngage does not accept the translation. Check this before you start translating.
- **Drag and drop emails become HTML emails.** After you upload a translation, you can no longer edit the email with the drag and drop editor.
- **Locales can be hidden in campaigns that were not created in the MoEngage dashboard.** If a campaign was created by another tool through the MoEngage API, its translations are saved but the dashboard may not show them. Campaigns created in the dashboard are not affected.

### Email templates

- **Overwriting templates may need to be turned on by MoEngage.** Creating new templates works right away. To upload a translation again and replace the existing template, ask your MoEngage Customer Success Manager or MoEngage support to turn on the template update API.
- **Preview text and older versions** of a template are not available.

### Not supported

- **Flows.** The app cannot translate the messages inside a flow. MoEngage lets other apps see that a flow exists and which messages it has, but not get the text of messages in a draft flow or save translations to a flow. This applies to every message in the flow: email, push, in-app and cards.
- **Cards, push, SMS and in-app campaigns.** Only email campaigns, email templates and content blocks can be translated.

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
